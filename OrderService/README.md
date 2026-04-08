# OrderService — API de Pedidos

API REST para gerenciamento de pedidos, construída com **.NET 8**, **Clean Architecture** e princípios de **Domain-Driven Design**.

---

## Como rodar

### Pré-requisitos
- Docker e Docker Compose instalados
- .NET 8 SDK (apenas para rodar local ou testes)

### Subir a aplicação completa
```bash
docker compose up --build
# ou com Makefile:
make up
```

A API estará disponível em `http://localhost:8080`  
Swagger UI: `http://localhost:8080/swagger`

### Rodar testes
```bash
make test             # todos os testes
make test-unit        # só unitários
make test-integration # só integração (banco InMemory)
make test-arch        # só arquitetura (valida dependências)
```

### Rodar localmente (sem Docker)
```bash
# 1. Suba só o banco
make db

# 2. Rode as migrations
make migrate

# 3. Suba a API
make run
```

### Comandos úteis (Makefile)
```bash
make up              # Sobe tudo com Docker
make down            # Para os containers
make db              # Sobe só o banco
make test            # Roda os testes
make migrate         # Aplica migrations
make migration NAME=AddCampo  # Nova migration
make logs            # Logs dos containers
make clean           # Reset completo (apaga banco)
```

---

## Endpoints

### Autenticação
```
POST /auth/token
Body: { "username": "admin", "password": "admin123" }
```

### Pedidos
```
POST   /orders                    → Cria um pedido
POST   /orders/{id}/confirm       → Confirma um pedido (idempotente)
POST   /orders/{id}/cancel        → Cancela um pedido (idempotente)
GET    /orders/{id}               → Busca pedido por ID
GET    /orders?page=1&pageSize=20 → Lista pedidos com paginação
```

### Produtos
```
GET    /products                  → Lista produtos com estoque disponível
```

### Dashboard
```
GET    /dashboard/summary         → Totais por status e receita de pedidos confirmados
```

### Health
```
GET    /health                    → Status geral da API + banco
GET    /health/ready              → Readiness probe (banco OK?)
GET    /health/live               → Liveness probe (app responde?)
```

Todos os endpoints (exceto `/auth/token`) requerem `Authorization: Bearer <token>`.

> **Dica:** use o arquivo `requests.http` na raiz do projeto com o VS Code REST Client ou JetBrains HTTP Client para testar todos os endpoints de forma interativa.

---

## Arquitetura

```
src/
 ├── OrderService.Domain          # Núcleo — entidades, regras, value objects
 ├── OrderService.Application     # Casos de uso, DTOs, interfaces
 ├── OrderService.Infrastructure  # EF Core, repositórios, banco
 └── OrderService.API             # Controllers, middleware, DI

tests/
 └── OrderService.UnitTests       # Testes unitários do domínio
```

### Por que Clean Architecture?

A Clean Architecture garante que as **regras de negócio não dependem de frameworks ou infraestrutura**. O domínio é testável de forma isolada — sem banco, sem HTTP. Isso significa:

- Posso trocar o banco (Postgres → SQL Server) sem tocar no domínio
- Posso trocar o EF Core sem reescrever a lógica de negócio
- Os testes unitários rodam sem nenhuma dependência externa

A regra de ouro aplicada: **dependências sempre apontam para dentro**. Domain não conhece Application; Application não conhece Infrastructure.

---

## Decisões técnicas

### Domínio (DDD)

Regras de negócio vivem **dentro das entidades**, não nos controllers nem nos use cases:

```csharp
order.AddItem(product, quantity); // valida estoque, cria item
order.Confirm();                  // valida transição de status
order.Cancel();                   // idempotente, restaura estoque
```

Isso garante que é impossível colocar o domínio em estado inválido, independente de quem chama o método.

### Idempotência

Confirmar ou cancelar um pedido que já está naquele estado **não lança exceção — retorna silenciosamente**:

```csharp
public void Confirm()
{
    if (Status == OrderStatus.Confirmed) return; // idempotente
    // ...
}
```

Isso é importante para tolerância a falhas: chamadas repetidas (ex: retry de rede) não causam erros desnecessários.

### Estoque

Optei pela abordagem **simples com `AvailableQuantity`** na entidade `Product`. Quando um item é adicionado ao pedido, o estoque é decrementado imediatamente. Ao cancelar, o estoque é restaurado.

Essa decisão foi intencional: uma reserva de estoque com tabela separada adicionaria complexidade (compensação, expiração de reserva) sem benefício real para o escopo do projeto. **Simples bem feito > complexo com bug.**

### Value Object: Money

O tipo `Money` encapsula valor + moeda, evitando que operações em moedas diferentes sejam feitas acidentalmente:

```csharp
var brl = new Money(100m, "BRL");
var usd = new Money(100m, "USD");
brl.Add(usd); // lança InvalidOperationException
```

Além disso, `Money` é um `record` — comparação por valor, imutável por design.

### Result Pattern

Os use cases retornam `Result<T>` em vez de lançar exceções para fluxo de negócio:

```csharp
var result = await _createOrder.ExecuteAsync(request);
if (!result.IsSuccess) return BadRequest(result.Error);
return Ok(result.Value);
```

Isso torna o fluxo explícito e evita o uso de exceções como controle de fluxo, o que melhora performance e legibilidade.

### Domain Events

O aggregate `Order` herda de `AggregateRoot` e coleta eventos de domínio internamente:

```csharp
// Dentro de Order.Confirm():
AddDomainEvent(new OrderConfirmedEvent(Id, Total.Amount));
```

Os eventos ficam guardados no aggregate até o `SaveChanges`. Isso prepara o terreno para futura integração com **MediatR** (publish após commit) ou **Outbox Pattern** (persistir eventos junto com o aggregate, garantindo entrega at-least-once para filas como RabbitMQ/Kafka). Não adiciona complexidade agora, mas demonstra que o design está preparado para escalar.

### Testes de Arquitetura

O projeto `OrderService.ArchTests` usa **NetArchTest** para garantir em tempo de CI que as regras de dependência da Clean Architecture não são violadas:

```csharp
// Se alguém colocar lógica de banco no Domain, esse teste quebra:
Domain_ShouldNotDependOn_Infrastructure() → FAIL
```

Isso elimina débito técnico silencioso — a arquitetura se autodefende.

### Performance

- `.AsNoTracking()` em todas as queries de leitura — evita overhead do change tracker
- Paginação com `.Skip().Take()` no banco — nunca carrega tudo em memória
- `Include` apenas quando necessário (GetById carrega itens; List não)

### Logs estruturados

Todos os use cases usam `ILogger` com log estruturado:

```csharp
_logger.LogInformation("Order {OrderId} confirmed", orderId);
```

Isso permite filtrar e agregar logs por `OrderId` em ferramentas como Seq, Grafana Loki, etc.

---

## Seed de dados

Ao subir a aplicação, 5 produtos são criados automaticamente no banco via `DbSeeder`. Você pode usar os IDs retornados pelo endpoint `GET /products` (ou ver no Swagger) para criar pedidos de teste.

---

## Tecnologias

| Tecnologia | Versão | Uso |
|---|---|---|
| .NET | 8.0 | Runtime |
| ASP.NET Core | 8.0 | API Web |
| Entity Framework Core | 8.0 | ORM |
| Npgsql | 8.0 | Driver PostgreSQL |
| JWT Bearer | 8.0 | Autenticação |
| xUnit | 2.7 | Testes unitários |
| Moq | 4.20 | Mocks nos testes |
| Docker | — | Containerização |
| PostgreSQL | 16 | Banco de dados |
