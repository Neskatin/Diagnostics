# Changelog

Notable changes to SecureHive.Diagnostics are recorded here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and version numbers follow [Semantic Versioning](https://semver.org/).

## [Unreleased]

### Changed

- **Breaking:** The libraries target .NET 11 instead of .NET 10.
- Packages are published to GitHub Packages instead of Azure Artifacts.
- Updated OpenTelemetry to 1.17.0.

## Version 1.0.0

### Added

- Activity helpers for named and typed scopes, root and ignored activities, status, links, baggage, and parent context.
- Source generated instrumentation members and typed activity tag and baggage setters.
- OpenTelemetry baggage injection filtering and ASP.NET Core request filtering and activity enrichment.
- Console, worker, and Web API samples.
- Package usage, contribution, and release documentation.
