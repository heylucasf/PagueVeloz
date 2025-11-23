# Pague Veloz API

Uma API construída com .NET 9 usando conceitos SOLID, Clean Architecture, Logs detalhados, entre outros.

## 🏗️ Arquitetura

Este projeto implementa boas praticas com **Clean Architecture** e **S.O.L.I.D** com a seguinte construção:

- **PV.Domain**: Contém entidades, enums, e interfaces
- **PV.Application**: UseCases, Handlers
- **PV.Infrastructure**: Contém acesso a dados, repositórios e implementações de serviços externos.
- **PV.API**: Contém endpoints da API, middleware e lógica de apresentação.
- **PV.Services.Tests**: Contem testes Unitários e Integração

## 🚀 Características

- **Clean Architecture** com clara separação de responsabilidades
- **CQRS Pattern** usando MediatR
- **API** Com .NET 9
- **Entity Framework Core** Com SQL Server
- **Structured Logging** Com Serilog
- **Input Validation** com FluentValidation
- **Global Exception Handling** middleware
- **Unit e Integration Tests** Com xUnit
- **Docker Support** com docker-compose
- **Swagger Documentation** para exploração da API
- **Retry com Backoff Exponencial** para resiliência
- **Controle de Concorrência** com Optimistic Locking (RowVersion)

## 📋 Endpoints da API

### Health
- `GET /health` - Health check

### Clients
- `POST /api/clients` - Cria um novo Cliente.
- `GET /api/clients` - Retorna todos os Clientes.
- `GET /api/clients/{document}` - Retorna o Cliente pelo Documento.
- `PUT /api/clients/{id}` - Atualiza o nome e documento do Cliente pelo ID.
- `DELETE /api/clients/{id}` - Deleta o Cliente pelo ID (soft delete).
- `PATCH /api/clients/{id}/restore` - Restaura um Cliente deletado.

### Accounts
- `POST /api/accounts` - Cria uma nova conta para o Cliente.
- `GET /api/accounts/{id}` - Retorna a conta pelo ID.
- `GET /api/clients/{clientId}/accounts` - Retorna todas as contas do Cliente.
- `PUT /api/accounts/{id}` - Atualiza o status da conta pelo ID.
- `DELETE /api/accounts/{id}` - Deleta a conta pelo ID (soft delete).
- `PATCH /api/accounts/{id}/restore` - Restaura uma conta deletada.

### Transactions
- `POST /api/transactions` - Cria uma nova transação.
- `GET /api/transactions/{id}` - Retorna a transação pelo ID.

### Transaction Events
- `POST /api/transactions/events` - Cria um novo evento de transação.
- `GET /api/transactions/events` - Retorna eventos de transação por TransactionId (query parameter).


## 🛠️ Pré-Requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server) ou [Docker](https://www.docker.com/)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) ou [Visual Studio Code](https://code.visualstudio.com/)

## 🚀 Iniciando

### Opção 1: Usando Docker (Recomendado)

1. **Clone o Repositório**
   ```bash
   git clone <repository-url>
   cd PagueVeloz
   ```

2. **Rode com Docker Compose**
   ```bash
   docker-compose up -d
   ```

3. **Rode as Migrations**
   ```bash
   cd PagueVeloz
   dotnet ef migrations add InitialCreate --project PV.Infrastructure --startup-project PV.API
   dotnet ef database update --project PV.Infrastructure --startup-project PV.API
   ```

4. **Acesso da API**
   - Health Check: http://localhost:8080/health
   - Swagger: http://localhost:8080/swagger
   - API: http://localhost:8080

### Opção 2: Local

1. **Clone o Repositório**
   ```bash
   git clone <repository-url>
   cd PagueVeloz
   ```

2. **Restaurar dependências**
   ```bash
   dotnet restore
   ```

3. **Rode as Migrations**
   ```bash
   cd PagueVeloz
   dotnet ef migrations add InitialCreate --project PV.Infrastructure --startup-project PV.API
   dotnet ef database update --project PV.Infrastructure --startup-project PV.API
   ```

4. **Rode a aplicação**
   ```bash
   dotnet run --project PV.API
   ```

5. **Acesso da API**
   - Health Check: http://localhost:7057/health ou http://localhost:5086/health
   - Swagger: https://localhost:7057/swagger
   - API: https://localhost:7057 ou http://localhost:5086

## 📊 Database Schema

### Tabela Accounts
- `id` (uniqueidentifier, PK)
- `client_id` (uniqueidentifier)
- `currency` (char(3))
- `balance` (decimal(18,2))
- `reserved_balance` (decimal(18,2))
- `credit_limit` (decimal(18,2))
- `RowVersion` (timestamp)
- `status` (nvarchar(20))
- `isDeleted` (boolean)
- `create_at` (datetime2(7))

### Tabela Clients
- `id` (uniqueidentifier, PK)
- `name` (nvarchar(200))
- `document` (nvarchar(50))
- `isDeleted` (boolean)
- `created_at` (datetime2(7))

### Tabela Transaction_Types
- `id` (int, PK)
- `name` (nvarchar)

### Tabela Transactions
- `id` (uniqueidentifier, PK)
- `sequence_number` (bigint)
- `reference_id` (nvarchar(50))
- `account_id` (uniqueidentifier)
- `TransactionTypeId` (int)
- `amount` (decimal(18,2))
- `currency` (char(3))
- `status` (nvarchar(20))
- `error_message` (nvarchar(max))
- `created_at` (datetime2(7))

### Tabela Transactions_events
- `id` (uniqueidentifier, PK)
- `transaction_id` (uniqueidentifier)
- `event_type` (nvarchar(50))
- `event_data` (nvarchar(max))
- `created_at` (datetime2(7))

## 🎯 API Examples

### Registra um novo Cliente
```bash
curl -X POST "http://localhost:8080/api/clients" \
     -H "Content-Type: application/json" \
     -d '{
       "name": "Fulano de tal",
       "document": "12345678900"
     }'
```

### Retorna Todos os Clientes
```bash
curl -X GET "http://localhost:8080/api/clients" \
     -H "Content-Type: application/json"
```

### Retorna o Cliente por Documento
```bash
curl -X GET "http://localhost:8080/api/clients/{document}" \
     -H "Content-Type: application/json"
```

### Altera o nome do Cliente por ID
```bash
curl -X PUT "http://localhost:8080/api/clients/{id}" \
     -H "Content-Type: application/json" \
     -d '{
       "name": "Fulano de tal",
       "document": "12345678900"
     }'
```

### Deleta o Cliente por ID
```bash
curl -X DELETE "http://localhost:8080/api/clients/{id}" \
     -H "Content-Type: application/json"
```

### Registra uma nova Conta para o Cliente
```bash
curl -X POST "http://localhost:8080/api/accounts" \
     -H "Content-Type: application/json" \
     -d '{
       "clientId": "GUID DO CLIENTE",
       "currency": "BRL",
       "initialBalance": 1000,
       "creditLimit": 1000
     }'
```

### Retorna a conta por ID
```bash
curl -X GET "http://localhost:8080/api/accounts/{id}" \
     -H "Content-Type: application/json"
```

### Retorna todas as Contas do Cliente por ID
```bash
curl -X GET "http://localhost:8080/api/clients/{clientId}/accounts" \
     -H "Content-Type: application/json"
```

### Altera o status da Conta por ID
```bash
curl -X PUT "http://localhost:8080/api/accounts/{id}" \
     -H "Content-Type: application/json" \
     -d '{
       "status": "active"
     }'
```

### Deleta a Conta por ID
```bash
curl -X DELETE "http://localhost:8080/api/accounts/{id}" \
     -H "Content-Type: application/json"
```

### Registra uma nova Transação - Crédito
```bash
curl -X POST "http://localhost:8080/api/transactions" \
     -H "Content-Type: application/json" \
     -d '{
        "referenceId": "TXN-001",
        "operation": "credit",
        "accountId": "GUID",
        "amount": 1000,
        "currency": "BRL",
        "metadata": {
          "description": "Depósito inicial"
        }
     }'
```

### Registra uma nova Transação - Débito
```bash
curl -X POST "http://localhost:8080/api/transactions" \
     -H "Content-Type: application/json" \
     -d '{
        "referenceId": "TXN-002",
        "operation": "debit",
        "accountId": "GUID",
        "amount": 50,
        "currency": "BRL",
        "metadata": {
          "description": "Pagamento de boleto"
        }
     }'
```

### Registra uma nova Transação - Reservar
```bash
curl -X POST "http://localhost:8080/api/transactions" \
     -H "Content-Type: application/json" \
     -d '{
        "referenceId": "TXN-003",
        "operation": "reserve",
        "accountId": "GUID",
        "amount": 1000,
        "currency": "BRL",
        "metadata": {
          "description": "Reserva para pagamento futuro"
        }
     }'
```

### Registra uma nova Transação - Capturar (pega o que está na reserva)
```bash
curl -X POST "http://localhost:8080/api/transactions" \
     -H "Content-Type: application/json" \
     -d '{
        "referenceId": "TXN-004",
        "operation": "capture",
        "accountId": "GUID",
        "amount": 100,
        "currency": "BRL",
        "metadata": {
          "description": "Retirando da reserva"
        }
     }'
```

### Registra uma nova Transação - Reverter (reverte transação de Débito e Crédito)
```bash
curl -X POST "http://localhost:8080/api/transactions" \
     -H "Content-Type: application/json" \
     -d '{
        "referenceId": "TXN-005",
        "operation": "reversal",
        "accountId": "GUID",
        "amount": 1000,
        "currency": "BRL",
        "metadata": {
          "original_reference": "TXN-001"
        }
     }'
```

### Registra uma nova Transação - Transferência
```bash
curl -X POST "http://localhost:8080/api/transactions" \
     -H "Content-Type: application/json" \
     -d '{
        "referenceId": "TXN-006",
        "operation": "transfer",
        "accountId": "GUID CONTA ORIGEM",
        "amount": 500,
        "currency": "BRL",
        "metadata": {
          "target_account_id": "GUID CONTA DESTINO",
          "description": "Transferência entre contas"
        }
     }'
```

## 🧪 Rodando os Testes

### Rode todos os Testes
```bash
dotnet test
```

### Rode com Coverage
```bash
powershell -ExecutionPolicy Bypass -File run_coverage.ps1
```

### Rode um Teste específico
```bash
dotnet test --filter "FullyQualifiedName~CreateTransactionHandleTests"
```

## 📁 Estrutura do Projeto

```
PagueVeloz/
├── PV.API/                          # API (Controllers, Middleware, Configurações)
│   ├── Controllers/                 # Endpoints/Controllers da aplicação
│   ├── appsettings.json             # Configurações da aplicação
│   ├── Dockerfile                   # Dockerfile específico da API
│   └── Program.cs                   # Ponto de entrada da aplicação
├── PV.Application/                  # Camada de Aplicação (DTOs, Services)
│   ├── DTOs/                        # Data Transfer Objects
│   └── UseCases/                    # Casos de Uso de negócio da aplicação
├── PV.Domain/                       # Camada de Domínio (Entities, Interfaces)
│   ├── Entities/                    # Entidades de domínio
│   ├── Enums/                       # Padrões Enums da aplicação
│   ├── Exceptions/                  # Casos de exceções da aplicação
│   ├── Interfaces/                  # Interfaces de repositórios
│   └── ValueObjects/                # Valores e validações de valores da aplicação
├── PV.Infrastructure/               # Camada de Infraestrutura (Data, Repositories)
│   ├── Data/                        # DbContext e configuração EF Core
│   │   └── Configurations/          # Configuração EF Core
│   ├── Migrations/                  # Migrações do banco de dados
│   └── Repositories/                # Implementações dos repositórios
├── PV.Services.Tests/               # Projetos de teste
│   ├── Unitario/                    # Testes unitários
│   └── Integracao/                  # Testes de integração
├── docker-compose.yml               # Configuração Docker Compose
├── run_coverage.ps1                 # Script para rodar cobertura de testes
└── README.md                        # Este arquivo
```

## 🔧 Configuração

### Variáveis de Ambiente

- `ASPNETCORE_ENVIRONMENT`: Environment (Development/Production)
- `ConnectionStrings__DefaultConnection`: Conexão Database
- `ASPNETCORE_URLS`: URLs que a aplicação vê

### Configuração de Logs

O aplicativo utiliza Serilog para registro estruturado com:
- Saída no console para desenvolvimento
- Registro em arquivo com arquivos rotativos diários
- Formato JSON estruturado para ambientes de produção

Os arquivos de registro são armazenados no diretório `logs/`.

## 🐳 Configuração do Docker

### Services
- **pv-api**: Aplicação .NET API
- **sqlserver**: SQL Server 2022

### Ports
- API: `8080:8080`
- SQL Server: `1433:1433`

### Volumes
- `sqlserver_data`: Dados persistentes do SQL Server
- `./logs`: Arquivos de log da API

## 🔐 Notas de Segurança

- Input validation com FluentValidation
- Global exception handling para prevenir vazamento de informações
- Controle de concorrência com Optimistic Locking
- Idempotência garantida via reference_id