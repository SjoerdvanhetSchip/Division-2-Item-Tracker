using System.Globalization;
using Division_2_Item_Tracker;
using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Services;
using Division_2_Item_Tracker.Services.ProtoTrack;
using Microsoft.AspNetCore.Localization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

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
    options.UseSqlite(BuildConnectionString(builder)));

builder.Services.Configure<CatalogOptions>(builder.Configuration.GetSection(CatalogOptions.SectionName));
builder.Services.AddHttpClient(ProtoTrackCatalogSource.HttpClientName, (serviceProvider, client) =>
{
    CatalogOptions options = serviceProvider.GetRequiredService<IOptions<CatalogOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseAddress);
});
builder.Services.AddSingleton<ProtoTrackCatalogSource>();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<CatalogSyncService>();
builder.Services.AddSingleton<CatalogSyncRunner>();
builder.Services.AddScoped<ItemCatalogService>();
builder.Services.AddScoped<GearModService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IPreferenceCookieStore, BrowserPreferenceCookieStore>();
builder.Services.AddScoped<IPreferenceSnapshot, PersistentPreferenceSnapshot>();
builder.Services.AddScoped<Preferences>();
builder.Services.AddScoped<ThemeApplier>();
builder.Services.AddHostedService<CatalogStartupSync>();

WebApplication app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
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

await app.RunAsync();

// Anchor a relative SQLite path to the content root, so the database always lands next to the app
// instead of in whatever directory happened to start the process.
static string BuildConnectionString(WebApplicationBuilder builder)
{
    string configured = builder.Configuration.GetConnectionString("ItemTracker")
                     ?? "Data Source=itemtracker.db";
    SqliteConnectionStringBuilder sqlite = new SqliteConnectionStringBuilder(configured);

    if (!Path.IsPathRooted(sqlite.DataSource))
    {
        sqlite.DataSource = Path.Combine(builder.Environment.ContentRootPath, sqlite.DataSource);
    }

    return sqlite.ToString();
}
