.PHONY: dev-up dev-down backend-build backend-test frontend-install frontend-test validate

dev-up:
	./scripts/dev/up.sh

dev-down:
	./scripts/dev/down.sh

backend-build:
	dotnet build src/backend/Project.slnx

backend-test:
	dotnet test src/backend/Project.slnx

frontend-install:
	cd src/frontend/web && pnpm install

frontend-test:
	cd src/frontend/web && pnpm lint && pnpm typecheck && pnpm test

validate:
	./scripts/ci/validate.sh
