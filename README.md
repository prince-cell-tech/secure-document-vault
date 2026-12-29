# Secure Document Vault

[![CI](https://github.com/prince-cell-tech/secure-document-vault/actions/workflows/ci.yml/badge.svg)](https://github.com/prince-cell-tech/secure-document-vault/actions/workflows/ci.yml)

An end-to-end encrypted document vault, built stage by stage from the feature
ladder in [`tasks.md`](tasks.md).

> **Unaudited.** This is a learning project. Do not upload other people's real
> documents — passports, land titles, medical records. Use your own test files,
> and say plainly in any write-up that it has not been audited.

## Status

Stage 1 — *A cupboard with a lock* — is in progress (see [`tasks.md`](tasks.md)).

- **Done:** account registration (`POST /api/accounts`) with validation,
  duplicate-email rejection and Argon2id password hashing; value objects for
  email, password, password hash and session tokens; domain sign-in and session
  validation.
- **In progress:** server-side sign-out, session persistence and the HTTP
  session/cookie endpoints; upload, list, download, delete, ownership checks
  and upload limits follow.
- **Spike done:** WebAuthn PRF key derivation passed on laptop and phone — see
  [`docs/spike-prf.md`](docs/spike-prf.md).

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

41 tests:

- 31 domain unit tests in `tests/SecureDocumentVault.Domain.Tests`
- 6 HTTP API tests for the registration endpoint (`WebApplicationFactory`)
- 4 EF Core/SQLite repository tests

Features are built one failing test at a time (red → green → refactor). The
tests use cheap Argon2 parameters so the suite stays fast; production defaults
to 64 MiB.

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

- **Stack: .NET 10 / C#.** `Domain` is pure C# with no ASP.NET dependency; `Web`
  is ASP.NET Core Minimal API serving plain HTML from `wwwroot`.
- **Solution format `.slnx`.** This is what `dotnet new sln` produces on .NET 10.
- **Tests: xUnit + FluentAssertions 7.2.0.** Pinned to 7.2.0, the last
  Apache-2.0 release; FluentAssertions 8 changed to a commercial license.
- **Passwords: Argon2id.** 64 MiB memory, 3 iterations, parallelism 1, with
  injectable `Argon2Parameters` so tests can use cheap parameters. Plaintext
  passwords are never stored.
- **Emails normalized to lowercase** when created, so duplicate checks are
  case-insensitive.
- **Sessions: opaque random token, hashed at rest.** 32 random bytes encoded as
  base64url (43 characters); only the lowercase SHA-256 hex digest is stored.
  Lifetime is 12 hours and expiry is enforced server-side.
- **Persistence: EF Core + SQLite for now.** The schema is currently created
  with `EnsureCreated()`; switch to EF Core migrations before adding the
  Sessions table.
- **Frontend: plain HTML for now.** No React, no build step. The browser-side
  crypto in Stage 5 will be vanilla JS (WebCrypto) in `wwwroot`.
- **Stage 5 key design (from the PRF spike).** Passkey PRF output →
  HKDF-SHA256 → non-extractable AES-GCM key; per-file keys are wrapped once per
  passkey. See [`docs/spike-prf.md`](docs/spike-prf.md).
- **Unaudited, demo-only.** See the warning above.

## Working style

This project is built test-first: one failing test, the smallest code to pass it,
then a refactor only while the suite is green. Each feature in `tasks.md` is a
separate red-green-refactor cycle.
