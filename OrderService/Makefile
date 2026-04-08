.PHONY: up down build test migrate seed logs clean

## Sobe toda a stack (banco + API)
up:
	docker compose up --build -d
	@echo "✅ API rodando em http://localhost:8080"
	@echo "📖 Swagger em http://localhost:8080/swagger"

## Para os containers
down:
	docker compose down

## Sobe apenas o banco (para dev local)
db:
	docker compose up postgres -d
	@echo "✅ Postgres rodando em localhost:5432"

## Roda todos os testes
test:
	dotnet test --logger "console;verbosity=normal"

## Cria uma nova migration (uso: make migration NAME=AddCampo)
migration:
	dotnet ef migrations add $(NAME) \
		--project src/OrderService.Infrastructure \
		--startup-project src/OrderService.API

## Aplica migrations pendentes
migrate:
	dotnet ef database update \
		--project src/OrderService.Infrastructure \
		--startup-project src/OrderService.API

## Roda a API localmente (sem Docker)
run:
	dotnet run --project src/OrderService.API

## Exibe logs dos containers
logs:
	docker compose logs -f

## Remove containers e volumes (reset completo do banco)
clean:
	docker compose down -v
	@echo "🗑️  Banco e volumes removidos"

## Mostra este help
help:
	@echo ""
	@echo "Comandos disponíveis:"
	@echo "  make up         → Sobe tudo com Docker"
	@echo "  make down       → Para os containers"
	@echo "  make db         → Sobe só o banco"
	@echo "  make test       → Roda os testes"
	@echo "  make migrate    → Aplica migrations"
	@echo "  make migration NAME=MinhaAlteracao → Cria nova migration"
	@echo "  make run        → Roda a API localmente"
	@echo "  make logs       → Exibe logs dos containers"
	@echo "  make clean      → Remove tudo (banco incluído)"
	@echo ""

## Roda apenas testes unitários
test-unit:
	dotnet test tests/OrderService.UnitTests --logger "console;verbosity=normal"

## Roda apenas testes de integração
test-integration:
	dotnet test tests/OrderService.IntegrationTests --logger "console;verbosity=normal"

## Roda testes de arquitetura (valida dependências entre camadas)
test-arch:
	dotnet test tests/OrderService.ArchTests --logger "console;verbosity=normal"

## Sobe com pgAdmin (http://localhost:5050, login: admin@admin.com / admin)
up-tools:
	docker compose --profile tools up --build -d
	@echo "✅ pgAdmin em http://localhost:5050"
