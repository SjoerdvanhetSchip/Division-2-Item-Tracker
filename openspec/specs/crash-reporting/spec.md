# crash-reporting Specification

## Purpose

Turns a failure into a local report and a ready-to-submit GitHub issue, so a user can report a crash
with its stack trace without the app holding a token or sending anything itself.

## Requirements

### Requirement: Crash report capture

The application SHALL capture a startup, request, or other unhandled process failure as a crash report
containing the application version, the operating system, the UTC time, the exception type and
message, and the full stack trace. It SHALL write the report to a file and SHALL show the user where
the file is. The application SHALL still fail or show its error page after writing the report.

#### Scenario: Startup failure

- **WHEN** the host fails to start
- **THEN** a report file is written and the console shows its path and the error summary

#### Scenario: Request failure

- **WHEN** an unhandled exception reaches the error page
- **THEN** the report is available from that page

#### Scenario: Stack trace included

- **WHEN** a report is written
- **THEN** it contains the exception's full stack trace

### Requirement: Report location

The report SHALL be written to the per-user data folder. When that folder cannot be created or
written, the application SHALL fall back to the system temporary folder instead of failing to report.

#### Scenario: Normal location

- **WHEN** the per-user data folder is writable
- **THEN** the report is written there

#### Scenario: Unwritable location

- **WHEN** the per-user data folder cannot be written
- **THEN** the report is written to the temporary folder and the user is told the path

### Requirement: Pre-filled issue link

The application SHALL build a link to the repository's new-issue page with the report as the issue
body and a short title naming the failure. It SHALL open or show that link for the user, who reviews
and submits it. The application SHALL NOT submit the issue itself and SHALL NOT contain a GitHub
token.

#### Scenario: Link contains the report

- **WHEN** the link is opened
- **THEN** the issue form is pre-filled with the title and the report text

#### Scenario: Nothing is sent automatically

- **WHEN** a crash is captured
- **THEN** no network request is made to GitHub and no issue exists until the user submits it

#### Scenario: Long report

- **WHEN** the report is longer than the URL can carry
- **THEN** the link keeps the beginning of the report plus the report file path, and stays a valid URL
