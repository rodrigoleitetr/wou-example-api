# WOU Example API

Este é um projeto template de exemplo em .NET Core que serve como base para outros desenvolvedores seguirem a estrutura e padrões estabelecidos.

## 📋 Estrutura do Projeto

```
wou-example-api/
├── src/
│   ├── API/                          # Camada de apresentação (Web API)
│   │   ├── Controllers/              # Controllers da API
│   │   ├── Middlewares/             # Middlewares (Autenticação, Error Handler)
│   │   └── HealthChecks/            # Health Checks
│   │
│   ├── modules/                      # Módulos da aplicação
│   │   └── Users/                    # Módulo de Usuários (projeto único)
│   │       ├── Application/         # Camada de Aplicação (pasta)
│   │       │   ├── DTOs/            # Data Transfer Objects
│   │       │   └── UseCases/        # Casos de Uso (CQRS)
│   │       ├── Domain/              # Camada de Domínio (pasta)
│   │       │   └── Entities/        # Entidades do domínio
│   │       ├── Infrastructure/      # Camada de Infraestrutura (pasta)
│   │       │   └── Repositories/    # Repositórios
│   │       └── Users.csproj         # Projeto único do módulo
│   │
│   └── shared/                       # Projetos compartilhados
│       ├── Shared.Application/      # Serviços compartilhados da aplicação
│       ├── Shared.Domain/            # Entidades e classes base compartilhadas
│       └── Shared.Infrastructure/    # Serviços de infraestrutura compartilhados
│
└── tests/                            # Testes
    ├── API.Tests.Unit/               # Testes unitários
    └── API.Tests.Integration/        # Testes de integração
```

## 🏗️ Arquitetura

O projeto segue os princípios de **Clean Architecture** e **Domain-Driven Design (DDD)**, organizando o código em camadas bem definidas:

### Camadas

1. **API**: Camada de apresentação, responsável por receber requisições HTTP e retornar respostas
2. **Application**: Contém a lógica de negócio da aplicação (Use Cases, DTOs)
3. **Domain**: Contém as entidades e regras de negócio puras
4. **Infrastructure**: Implementações de acesso a dados, cache, filas, etc.

### Padrões Utilizados

- **CQRS (Command Query Responsibility Segregation)**: Separação entre comandos (writes) e queries (reads)
- **Repository Pattern**: Abstração do acesso a dados
- **MediatR**: Implementação do padrão Mediator para desacoplamento
- **DTOs**: Objetos de transferência de dados entre camadas

## 📦 Estrutura de Dados

### Entidades

#### User
- Id
- Name
- Email
- Status
- UpdatedAt
- CreatedAt
- LastLoginAt

#### Role
- Id
- Code (ADMIN, HR, SRS, DIRECTOR, etc.)
- Title
- Description

#### Permission
- Id
- Code (CREATE_CLIENT, UPDATE_CLIENT, ACCESS_DASHBOARD_X, etc.)
- Description

#### UserRole
- Id
- UserId
- RoleId

#### RolePermission
- Id
- RoleId
- PermissionId

## 🚀 Como Usar

### Pré-requisitos

- .NET 8.0 SDK ou superior
- Visual Studio 2022 ou VS Code

### Executando o Projeto

```bash
# Restaurar dependências
dotnet restore

# Compilar o projeto
dotnet build

# Executar a API
cd src/API
dotnet run
```

### Executando Testes

```bash
# Executar todos os testes
dotnet test

# Executar apenas testes unitários
dotnet test tests/API.Tests.Unit

# Executar apenas testes de integração
dotnet test tests/API.Tests.Integration
```

## 📝 Notas Importantes

- Este é um **template/esqueleto** - as implementações de infraestrutura (banco de dados, cache, filas) não estão implementadas
- Os métodos estão marcados com `TODO` indicando onde a implementação deve ser feita
- A estrutura está preparada para receber implementações de:
  - Entity Framework Core ou outro ORM
  - Redis ou AWS para cache
  - Filas (RabbitMQ, SQS, etc.)
  - Telemetria e Logs
  - Autenticação e Autorização

## 🔧 Tecnologias Utilizadas

- .NET 8.0
- ASP.NET Core Web API
- MediatR (CQRS)
- FluentValidation
- AutoMapper
- xUnit (Testes)
- Moq (Mocks para testes)

## 📚 Próximos Passos

1. Implementar acesso a banco de dados (Entity Framework Core)
2. Configurar autenticação e autorização (JWT)
3. Implementar cache (Redis/AWS)
4. Configurar filas para processamento assíncrono
5. Adicionar telemetria e logging estruturado
6. Implementar tratamento de erros robusto
7. Adicionar documentação da API (Swagger/OpenAPI)

## 🤝 Contribuindo

Este é um template de exemplo. Sinta-se livre para adaptá-lo às necessidades do seu projeto, mantendo a estrutura base e os padrões estabelecidos.

