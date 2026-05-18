# Environment Files

This folder contains example environment files.

Commit only `*.env.example`.

Never commit real `.env` files.

Recommended flow:

```bash
cp env/development.env.example env/development.env
```

Then fill in local values.

For Staging and Production, prefer CI/CD environment secrets, Kubernetes Secrets, External Secrets, SOPS, Vault/OpenBao, or cloud secret managers instead of committed `.env` files.
