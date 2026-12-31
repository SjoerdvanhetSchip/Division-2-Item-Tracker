using System.Diagnostics;
using System.Globalization;
using Division_2_Item_Tracker;
using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Services;
using Division_2_Item_Tracker.Services.ProtoTrack;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

DatabaseLocation? database = null;
WebApplicationBuilder? builder = null;
Exception? reported = null;
string context = "Startup";

void CaptureUnhandled(Exception exception, string unhandledContext)
{
    if (ReferenceEquals(exception, reported))
    {
        return;
    }

    try
    {
        string repository = builder?.Configuration.GetValue<string>(UpdateOptions.RepositoryKey)
            ?? new UpdateOptions().Repository;
        CrashReport report = CrashReporter.Capture(
            exception,
            unhandledContext,
            database is null ? null : Path.GetDirectoryName(database.DataSourcePath),
            repository,
            TimeProvider.System);

        Console.Error.WriteLine("Division 2 Item Tracker encountered an unhandled failure.");
        Console.Error.WriteLine($"Report: {report.FilePath ?? "(could not be written)"}");
        Console.Error.WriteLine($"Report this on GitHub: {report.IssueUrl}");
    }
    catch (Exception)
    {
        // A crash handler must never replace the original failure.
    }
}

AppDomain.CurrentDomain.UnhandledException += (_, eventArgs) =>
{
    Exception exception = eventArgs.ExceptionObject as Exception
        ?? new InvalidOperationException("An unhandled non-exception object was thrown.");
    CaptureUnhandled(exception, "Unhandled");
};
TaskScheduler.UnobservedTaskException += (_, eventArgs) =>
{
    CaptureUnhandled(eventArgs.Exception, "Unhandled");
    eventArgs.SetObserved();
};

try
{
    WebApplicationOptions hostOptions = new()
    {
        Args = args,
        ContentRootPath = ContentRootLocator.Resolve(AppContext.BaseDirectory, Directory.GetCurrentDirectory())
    };
    builder = WebApplication.CreateBuilder(hostOptions);

    DatabaseLocation resolved = DatabaseLocator.Resolve(
        builder.Configuration.GetConnectionString("ItemTracker"),
        builder.Environment.ContentRootPath,
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
    resolved.EnsureDirectoryExists();
    await LegacyDatabaseAdoption.AdoptAsync(resolved, builder.Environment.ContentRootPath);
    database = resolved;
    builder.Services.AddSingleton(resolved);

    builder.Services.AddRazorComponents()
        .AddInteractiveServerComponents();

    builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
    builder.Services.Configure<RequestLocalizationOptions>(options =>
    {
        List<CultureInfo> cultures = SupportedCulture.All.Select(culture => culture.Culture).ToList();

        options.DefaultRequestCulture = new RequestCulture(SupportedCulture.Default.Culture);
        options.SupportedCultures = cultures;
        options.SupportedUICultures = cultures;
        options.FallBackToParentCultures = true;
        options.FallBackToParentUICultures = true;
        options.RequestCultureProviders =
        [
            new CookieRequestCultureProvider { CookieName = CulturePreference.CookieName }
        ];
    });

    builder.Services.AddDbContextFactory<ItemTrackerDbContext>(options =>
        options.UseSqlite(resolved.ConnectionString));

    builder.Services.Configure<CatalogOptions>(builder.Configuration.GetSection(CatalogOptions.SectionName));
    builder.Services.AddHttpClient(ProtoTrackCatalogSource.HttpClientName, (serviceProvider, client) =>
    {
        CatalogOptions options = serviceProvider.GetRequiredService<IOptions<CatalogOptions>>().Value;
        client.BaseAddress = new Uri(options.BaseAddress);
    });
    builder.Services.AddSingleton<ProtoTrackCatalogSource>();

    builder.Services.Configure<UpdateOptions>(builder.Configuration.GetSection(UpdateOptions.SectionName));
    builder.Services.AddHttpClient(UpdateChecker.HttpClientName, (serviceProvider, client) =>
    {
        UpdateOptions options = serviceProvider.GetRequiredService<IOptions<UpdateOptions>>().Value;
        client.BaseAddress = new Uri(options.ApiBaseAddress);
        client.Timeout = TimeSpan.FromSeconds(10);
    });
    builder.Services.AddSingleton<UpdateChecker>();

    builder.Services.AddSingleton(TimeProvider.System);
    builder.Services.AddSingleton<CatalogSyncService>();
    builder.Services.AddSingleton<CatalogSyncRunner>();
    builder.Services.AddScoped<ItemCatalogService>();
    builder.Services.AddScoped<ItemAuthoringService>();
    builder.Services.AddScoped<GearModService>();
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<IPreferenceCookieStore, BrowserPreferenceCookieStore>();
    builder.Services.AddScoped<IPreferenceSnapshot, PersistentPreferenceSnapshot>();
    builder.Services.AddScoped<Preferences>();
    builder.Services.AddScoped<ThemeApplier>();
    builder.Services.AddHostedService<CatalogStartupSync>();

    WebApplication app = builder.Build();

    string? configuredUrls = builder.Configuration["Urls"];
    bool usesHttps = HostAddresses.UsesHttps(configuredUrls);
    bool openBrowser = builder.Configuration.GetValue("Launch:OpenBrowser", true);

    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/error", createScopeForErrors: true);
        if (usesHttps)
        {
            app.UseHsts();
        }
    }

    if (usesHttps)
    {
        app.UseHttpsRedirection();
    }

    app.UseRequestLocalization();
    app.UseStaticFiles();
    app.UseAntiforgery();

    app.MapRazorComponents<App>()
        .AddInteractiveServerRenderMode();

    using (IServiceScope scope = app.Services.CreateScope())
    {
        IDbContextFactory<ItemTrackerDbContext> dbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ItemTrackerDbContext>>();
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync();
        await DatabaseInitializer.InitializeAsync(db);
    }

    await app.StartAsync();

    Uri? launchUrl = BrowserLaunch.Decide(
        configuredUrls, app.Environment.IsDevelopment(), openBrowser, Environment.UserInteractive);
    if (launchUrl is not null)
    {
        try
        {
            Process.Start(new ProcessStartInfo(launchUrl.AbsoluteUri) { UseShellExecute = true });
        }
        catch (Exception exception)
        {
            app.Logger.LogWarning(exception, "Could not open the browser at {Url}.", launchUrl);
        }
    }

    context = "Shutdown";
    await app.WaitForShutdownAsync();
}
catch (Exception exception)
{
    string repository = builder?.Configuration.GetValue<string>(UpdateOptions.RepositoryKey)
        ?? new UpdateOptions().Repository;
    CrashReport report = CrashReporter.Capture(
        exception,
        context,
        database is null ? null : Path.GetDirectoryName(database.DataSourcePath),
        repository,
        TimeProvider.System);

    Console.Error.WriteLine(context == "Startup"
        ? "Division 2 Item Tracker could not start."
        : "Division 2 Item Tracker stopped with an error.");
    Console.Error.WriteLine($"Report: {report.FilePath ?? "(could not be written)"}");
    Console.Error.WriteLine($"Report this on GitHub: {report.IssueUrl}");

    reported = exception;
    throw;
}
