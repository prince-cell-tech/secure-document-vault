# 📋 Task List

## 🚧 Working

- [~] Solution skeleton (.NET 10 + HTML + xUnit) #setup p:high
  - [x] create SecureDocumentVault.slnx
  - [x] create src/SecureDocumentVault.Domain (pure C#, no ASP.NET)
  - [x] create src/SecureDocumentVault.Web (ASP.NET Core host)
  - [x] create tests/SecureDocumentVault.Domain.Tests (xUnit)
  - [x] create tests/SecureDocumentVault.Web.Tests (xUnit + WebApplicationFactory)
  - [x] create the HTML frontend in wwwroot (no React, no build step)
  - [x] wire project references and the Mvc.Testing package
  - [ ] first red-green-refactor cycle to prove the loop

## 📋 Pending

- [ ] Spike: PRF probe, throwaway #spike #stage5 p:high
  - [x] Add spike/prf.html as a plain HTML page served from wwwroot
  - [x] Register a passkey with prf: {} and read prf.enabled
  - [x] Evaluate PRF on get() with a fixed 32-byte salt
  - [x] Run it twice and confirm the 32-byte secret is byte-identical
  - [ ] HKDF-SHA256 derive an AES-GCM key from the PRF output
  - [ ] Encrypt one line, drop the key, re-derive and decrypt
  - [x] Test on phone and laptop, record PRF support per device
  - [ ] Delete the spike and write down findings for Stage 5

- [ ] Write the threat model paragraph #decision #security p:high
  - [ ] Who are the documents hidden from
  - [ ] Who can still read them
  - [ ] What happens when every device and the recovery paper are lost

- [ ] Stage 1: A cupboard with a lock #stage1 p:high
  - [ ] 1. Create an account (EASY)
  - [ ] 2. Hash passwords with Argon2id, never store the password (EASY)
  - [ ] 3. Sign in and sign out, invalidating the session server-side (EASY)
  - [ ] 4. Upload a file (EASY)
  - [ ] 5. List, download and delete (EASY)
  - [ ] 6. Ownership check: signed in AND owns the file; test /files/40 to /files/41 (EASY, easy to forget)
  - [ ] 7. Size and type limits, reject SVG and HTML (EASY)

- [ ] Stage 2: Making it respectable #stage2 p:high
  - [ ] 8. Verify the email address (MEDIUM)
  - [ ] 9. Single-use, fast-expiring password reset (MEDIUM)
  - [ ] 10. Backoff on failed logins, never hard-lock the account (MEDIUM)
  - [ ] 11. Readable activity log (MEDIUM)
  - [ ] 12. Per-account storage quota (EASY)
  - [ ] 13. Encrypt files at rest on the server, still not a vault (MEDIUM)
  - [ ] 14. Malware-scan uploads with ClamAV (MEDIUM)
  - [ ] 15. DECISION: previews and thumbnails, or none (MEDIUM)

- [ ] Stage 3: Sign in with Google (OAuth) #stage3 p:high
  - [ ] 16. Basic Google sign-in (MEDIUM)
  - [ ] 17. state + PKCE via a library, do not hand-roll (MEDIUM)
  - [ ] 18. Link OAuth to an existing account only after proving control (HARD)
  - [ ] 19. DECISION: require a second sign-in method (HARD)

- [ ] Stage 4: Passkeys #stage4 p:high
  - [ ] 20. Register a passkey (MEDIUM)
  - [ ] 21. Sign in with a passkey (MEDIUM)
  - [ ] 22. More than one passkey per account, not optional (MEDIUM)
  - [ ] 23. Name and remove passkeys (EASY once the above works)
  - [ ] 24. Fallback for devices without passkeys, decide what it costs (MEDIUM)

- [ ] Stage 5: The part that makes it a vault #stage5 p:high
  - [ ] 25. Encrypt in the browser before upload (HARD)
  - [ ] 26. Per-file key wrapped by the master key (HARD)
  - [ ] 27. Derive the master key from the passkey PRF output with HKDF (HARD)
  - [ ] 28. Wrap every file key once per passkey, the trap (HARD)
  - [ ] 29. Encrypt names, folder names and notes too (MEDIUM)
  - [ ] 30. DECISION: recovery when every device is gone (HARD)

- [ ] Stage 6: Sharing without peeking #stage6 p:high
  - [ ] 31. Share one file via the recipient public key (VERY HARD)
  - [ ] 32. Revoke a share: re-key and re-encrypt, say plainly that copies persist (VERY HARD)
  - [ ] 33. Search inside encrypted documents in the browser (VERY HARD)

- [ ] Stage 7: Living with it #stage7 p:high
  - [ ] 34. Restore a backup for real, monthly (MEDIUM)
  - [ ] 35. Account deletion that reaches bytes and backups (MEDIUM)
  - [ ] 36. Uptime checks and error alerts (MEDIUM)
  - [ ] 37. Revisit and update the threat model before shipping (ONE PARAGRAPH)

## ✅ Done

- [x] Bootstrap repo (TCR skipped) #setup p:high
  - [x] git init on main
  - [x] .gitignore, .editorconfig and global.json
  - [x] skip grit-tcr and the TCR workflow

- [x] README: unaudited and demo-only #safety p:high
  - [x] State plainly that this is unaudited
  - [x] Policy: only your own test files, never other people's real documents
  - [x] Document the run steps, layout and decisions
