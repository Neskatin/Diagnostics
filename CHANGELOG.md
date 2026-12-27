# Changelog

Notable changes to SecureHive.Diagnostics are recorded here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and version numbers follow [Semantic Versioning](https://semver.org/).

## [Unreleased]

## [1.1.0] - 2026-12-27

### Added

- Native AOT and trimming support for all packages.
- `ActivityExtensionsAttribute.JsonSerializerContext` to serialize JSON tag values with a source-generated context, validated by diagnostic `SHOTEL007`.
- Native AOT sample, run by `make aot`.

## [1.0.0] - 2026-12-25

### Added

- Activity helpers for named and typed scopes, root and ignored activities, status, links, baggage, and parent context.
- Source generated instrumentation members and typed activity tag and baggage setters.
- OpenTelemetry baggage injection filtering and ASP.NET Core request filtering and activity enrichment.
- Console, worker, and Web API samples.
- Package usage, contribution, and release documentation.
