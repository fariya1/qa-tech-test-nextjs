# Api.HttpTests — README

This repository contains HTTP integration tests (`Api.HttpTests`) for the Next.js sample API. The tests use RestSharp and xUnit to exercise the running Next.js API at `http://localhost:3000` by default.

Contents:
- `Clients/ImagesApiClient.cs` — RestSharp client used by tests
- `Builders/ImageRequestBuilder.cs` — test data builder
- `Fixtures/ApiClientFixture.cs` — test fixture that constructs the client and optionally waits for the API
- Test files (e.g. `ImageApiDeleteTests.cs`)

---

## Prerequisites

- .NET SDK 8.0 (matches `net8.0` target framework)
- Node.js 18.18 or later (required to run the Next.js application)
- A terminal (PowerShell / Command Prompt) or IDE (Visual Studio 2022)

---

## NuGet packages (referenced in `Api.HttpTests.csproj`)

The test project references the following NuGet packages:

- `Microsoft.NET.Test.Sdk` — 17.9.0
- `xunit` — 2.6.6
- `xunit.runner.visualstudio` — 2.5.4
- `coverlet.collector` — 6.0.0
- `FluentAssertions` — 6.12.0
- `Microsoft.Extensions.Configuration` — 8.0.0
- `Microsoft.Extensions.Configuration.Json` — 8.0.0
- `RestSharp` — 114.0.0

These are defined in `Api.HttpTests.csproj` (line references):
- See `Api.HttpTests.csproj` for exact item group and versions.

---

## NPM / Frontend dependencies & plugins

The web application (Next.js) uses typical npm tooling. The repository includes:

- Next.js app (run via `npm run dev`)
- Swagger / OpenAPI middleware (`next-swagger-doc`) used to expose `/api/doc`
- ESLint configuration (`eslint.config.mjs`)
- Playwright (optional) for browser tests — if Playwright tests are used, install Playwright dev dependencies and browsers.

Recommended local install commands (from repository root):
