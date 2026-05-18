# Security Model

## Baseline Rules

- Never return stored secrets in plaintext.
- Never log secrets.
- Validate input on backend even if frontend validates with Zod.
- Enforce authorization in Application use cases.
- Use HTTPS in real environments.
- Use secure cookies or bearer tokens depending on architecture.
- Keep CORS restrictive.
- Add audit logs for security-relevant operations.
- Use dependency scanning and secret scanning in CI.

## Secret Handling

Secrets may briefly exist in plaintext during user input and during controlled runtime resolution.

Stored secrets must not be displayed again in plaintext.

Logs must redact:

```text
password
token
apiKey
privateKey
connection string credentials
resolved secret values
```
