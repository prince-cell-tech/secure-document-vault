# Secure Document Vault

[![CI](https://github.com/prince-cell-tech/secure-document-vault/actions/workflows/ci.yml/badge.svg)](https://github.com/prince-cell-tech/secure-document-vault/actions/workflows/ci.yml)

An end-to-end encrypted document vault, built stage by stage from the feature
ladder in [`tasks.md`](tasks.md).

> **Unaudited.** This is a learning project. Do not upload other people's real
> documents — passports, land titles, medical records. Use your own test files,
> and say plainly in any write-up that it has not been audited.

## Requirements

- [.NET SDK 10.0.100+](https://dotnet.microsoft.com/download) — pinned in
  `global.json` (`rollForward: latestFeature`, so 10.0.1xx works).
- A modern browser. Stage 4/5 need WebAuthn passkeys and the PRF extension
  (Chrome/Edge are the safest bet).

Nothing else is required. There is no Node/React build step; the frontend is
plain HTML served by ASP.NET Core.

## Run

```bash
dotnet run --project src/SecureDocumentVault.Web
```

Then open the URL printed in the console (usually `http://localhost:5xxx`).
`dotnet watch --project src/SecureDocumentVault.Web` reloads on changes.

## Test

```bash
dotnet test
```

The suite is currently empty on purpose: the first feature starts with a failing
test, then the minimal code to pass it.

## Layout

```
SecureDocumentVault.slnx          # .NET 10 XML solution format
src/
  SecureDocumentVault.Domain/     # pure C#: accounts, hashing, ownership, keys
  SecureDocumentVault.Web/        # ASP.NET Core host + wwwroot (plain HTML)
tests/
  SecureDocumentVault.Domain.Tests/  # xUnit — fast unit tests
  SecureDocumentVault.Web.Tests/     # xUnit + WebApplicationFactory
tasks.md                          # the build plan, stage by stage
```

`Domain` has no ASP.NET dependency, so its tests stay fast and focused on logic.
The web layer stays thin: it wires HTTP to the domain and serves the page.

## Decisions so far

- **Frontend: plain HTML for now.** No React, no build step. The browser-side
  crypto in Stage 5 will be vanilla JS (WebCrypto) in `wwwroot`.
- **TCR/grit-tcr skipped.** Plain git; commit manually.
- **Solution format `.slnx`.** This is what `dotnet new sln` produces on .NET 10.
- **Unaudited, demo-only.** See the warning above.

## Working style

This project is built test-first: one failing test, the smallest code to pass it,
then a refactor only while the suite is green. Each feature in `tasks.md` is a
separate red-green-refactor cycle.
