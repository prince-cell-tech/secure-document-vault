# PRF spike findings

**Date:** 2026-11-28
**Status:** passed on laptop and phone.

## What was tested

`src/SecureDocumentVault.Web/wwwroot/spike/prf.html` (throwaway page):

1. Register a passkey with `extensions: { prf: {} }` and read
   `getClientExtensionResults().prf.enabled`.
2. Evaluate PRF twice on `get()` with a fixed 32-byte salt and compare the
   outputs byte for byte.
3. Derive an AES-GCM key with HKDF-SHA256, encrypt a line, then re-derive the
   key on a **fresh** passkey unlock and decrypt.

## Results

| Device | Browser | PRF enabled | Stable across unlocks | Round-trip |
|---|---|---|---|---|
| Laptop | desktop browser | `true` | `true` | `true` |
| Phone | mobile browser | `true` (implied by round-trip) | `true` (implied) | `true` |

> Fill in the exact phone model and browser versions here if you want a precise
> record (e.g. "Pixel 8, Chrome 132" / "iPhone 15, Safari 18.2").

## Design implications for Stage 5

- Use the passkey PRF extension with a fixed salt. The output is a stable
  32-byte secret **per passkey**.
- Derive the AES key with HKDF-SHA256:
  - `salt`: a fixed 32-byte value (public, not secret)
  - `info`: a domain-separation string such as
    `secure-document-vault-aes-gcm-v1`
  - output: a 256-bit AES-GCM key, **non-extractable**
- Encrypt with AES-GCM using a fresh 12-byte IV per encryption. Store only the
  IV and ciphertext.
- **A different passkey produces a different PRF secret.** Every file key must
  be wrapped once per passkey (Stage 5 item 28). Adding a device means
  unwrapping all file keys on an existing device and re-wrapping them for the
  new passkey.
- Never send the PRF output or the derived key to the server.

## Caveats

- The spike faked the WebAuthn challenge client-side. The real flow must use a
  server-issued, single-use challenge.
- `localStorage` held the credential id and ciphertext in the spike. The real
  app stores the credential id (public) and ciphertext on the server, and never
  stores the key.
- The spike is throwaway. Delete `wwwroot/spike/prf.html` once this note is
  enough to build Stage 5.
