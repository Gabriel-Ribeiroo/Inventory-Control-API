# 🏛️ Arquitetura

O back-end segue a **Arquitetura Hexagonal (Ports & Adapters)**. A regra central é que as dependências apontam sempre para dentro: o domínio não conhece banco, HTTP nem JWT. Ele só declara *portas* (interfaces), e as camadas externas fornecem as implementações.

## 📦 Projetos e dependências

```mermaid
flowchart LR
    subgraph feed["FeedNuGetLocal"]
        Lib["📦 Lib<br/><i>(pacote NuGet)</i><br/>Validadores do domínio"]
    end

    API["🚀 API<br/>Program.cs, DI,<br/>appsettings"]
    Adapters["🔌 Adapters<br/>Controllers, Middleware,<br/>EF Core, JWT, Argon2"]
    Core["💎 Core<br/>Domínio, Usecases,<br/>Portas (interfaces)"]
    CoreT["🧪 CoreT<br/>xUnit"]
    LibTests["🧪 Lib.Tests<br/>xUnit"]

    API -->|ProjectReference| Adapters
    Adapters -->|ProjectReference| Core
    Core -->|PackageReference 2.0.0| Lib
    CoreT -->|ProjectReference| Core
    LibTests -->|ProjectReference| Lib
```

| Projeto | Responsabilidade | Depende de |
|---|---|---|
| **Lib** (`InventoryControlValidation/Lib`) | Regras de validação de campos (nome, preço, EAN-13, e-mail, senha...). Retorna um `ValidationResult` com as mensagens. | Nada além do .NET |
| **Core** (`src/Core`) | Entidades do domínio, regras de negócio (usecases) e portas de saída (`IProductRepository`, `IUnitOfWork`, `ITokenGenerator`...). | `Lib` via **NuGet** |
| **Adapters** (`src/Adapters`) | *In:* controllers e middleware de erros. *Out:* EF Core (DbContext, repositórios, migrations), geração de JWT e hash de senha (Argon2). | `Core` |
| **API** (`src/API`) | Ponto de entrada: monta a injeção de dependência, configura autenticação, CORS e banco, roda os seeds. | `Adapters` |
| **CoreT** (`tests/CoreT`) | Testes unitários do domínio e dos usecases, usando repositórios *fake*. | `Core` |

> **Por que Usecases em vez de "Services"?** Cada caso de uso é uma classe com um único método `ExecuteAsync` (ex.: `CreateTransactionUsecase`). Eles cumprem o papel dos *Services* do padrão Controller → Service: concentram a regra de negócio e são injetados nos controllers por DI. A diferença é que cada classe tem uma responsabilidade só (SRP), o que deixa os testes menores e mais diretos.

## 🔄 Fluxo de uma requisição

Exemplo: `POST /api/transactions` (registrar uma saída de estoque).

```mermaid
sequenceDiagram
    autonumber
    participant C as Cliente (Angular)
    participant MW as ErrorHandlingMiddleware
    participant Auth as JWT Bearer
    participant Ctrl as TransactionsController
    participant UC as CreateTransactionUsecase
    participant Dom as Product / Transaction<br/>(domínio + Lib)
    participant Repo as Repositórios + UnitOfWork
    participant DB as SQLite

    C->>MW: POST /api/transactions + Bearer token
    MW->>Auth: valida token (assinatura, expiração, usuário ativo)
    Auth->>Ctrl: usuário autenticado
    Ctrl->>UC: ExecuteAsync(command)
    UC->>Repo: GetOneAsync(productId)
    Repo->>DB: SELECT
    UC->>Dom: Transaction.Create(...) → TransactionValidator (Lib)
    UC->>Dom: product.RemoveStock(qtd)
    UC->>Repo: RegisterUpdate + RegisterCreate
    UC->>Repo: CommitAsync()
    Repo->>DB: UPDATE + INSERT (uma transação)
    UC-->>Ctrl: CreateTransactionResponse
    Ctrl-->>C: 201 Created + Location

    Note over MW,Dom: Se a Lib reprovar os dados → ValidationException<br/>→ o middleware responde 400 com as mensagens da Lib
```

O controller não tem regra nenhuma: ele converte o DTO em *command*, chama o usecase e devolve o status HTTP. Quem decide se a operação é válida é o domínio (com a `Lib`) e o usecase.

### Mapeamento de erros

As exceções do domínio são traduzidas pelo `ErrorHandlingMiddleware` (`src/Adapters/In/Middlewares`):

| Exceção | Status | Quando acontece |
|---|---|---|
| `ValidationException` | **400** | Dados reprovados pela `Lib` (as mensagens vão em `errors`) |
| `UnauthorizedException` | **401** | Login com e-mail ou senha inválidos |
| `NotFoundException` | **404** | Id inexistente |
| `ConflictException` | **409** | Estoque insuficiente, produto inativo, alteração concorrente |
| `DomainException` | **422** | Outras violações de regra de negócio |
| Qualquer outra | **500** | Erro inesperado (é registrado no log, sem expor detalhes) |

JSON malformado e campos obrigatórios ausentes são barrados antes, pelo `[ApiController]`, com **400**.

## 🗃️ Modelo de dados

```mermaid
erDiagram
    CATEGORY ||--o{ PRODUCT : "agrupa"
    PRODUCT  ||--o{ TRANSACTION : "é movimentado em"
    USER     ||--o{ TRANSACTION : "registra"

    CATEGORY {
        Guid Id PK
        string Name "único, 3-50"
        string Description "opcional, até 200"
        bool IsActive
    }
    PRODUCT {
        Guid Id PK
        string Name "3-100"
        string Barcode "EAN-13, único"
        decimal Price "maior que 0, 2 casas"
        int MinimumStock "maior ou igual a 0"
        int CurrentStock "maior ou igual a 0, concurrency token"
        bool IsActive
        Guid CategoryId FK
    }
    TRANSACTION {
        Guid Id PK
        Guid ProductId FK
        Guid UserId FK
        string Type "Input ou Output"
        int Quantity "maior que 0"
        string Description "opcional, até 200"
        DateTime CreatedAt
    }
    USER {
        Guid Id PK
        string Name "3-50"
        string Email "único"
        string PasswordHash "Argon2"
        string Role "Admin ou Operator"
        bool IsActive
    }
```

- Todos os relacionamentos são **1:N** com `OnDelete(Restrict)`: não dá para apagar uma categoria com produtos, nem um produto com movimentações. Por isso a remoção é feita por **desativação** (`IsActive = false`).
- `CurrentStock` é um *concurrency token*: se duas movimentações do mesmo produto acontecem ao mesmo tempo, a segunda recebe **409** em vez de sobrescrever o estoque.
- Os ids são `Guid` versão 7 (ordenáveis por tempo).

### Migrations

| Migration | O que mudou |
|---|---|
| `InitialCreate` | Tabelas `Categories` e `Products` |
| `UserTable` | Tabela `Users` |
| `ProductCurrentStock` | Coluna `CurrentStock` em `Products` |
| `TransactionTable` | Tabela `Transactions` com FKs para `Products` e `Users` |

## 🔐 Autenticação e autorização

```mermaid
flowchart LR
    A[POST /api/users/login] -->|e-mail + senha| B{LoginUsecase}
    B -->|Argon2 confere o hash| C[JwtGenerator]
    C -->|token assinado HS256<br/>expira em 60 min| D[Cliente]
    D -->|Authorization: Bearer ...| E[Endpoints protegidos]
    E --> F{Token válido<br/>e usuário ativo?}
    F -->|não| G[401]
    F -->|sim, mas sem o perfil exigido| H[403]
    F -->|sim| I[200 / 201 / 204]
```

- **Fallback policy:** todo endpoint exige autenticação por padrão. Só o login tem `[AllowAnonymous]`.
- **Perfis:** a escrita em categorias, produtos e usuários exige `[Authorize(Roles = "Admin")]`. Qualquer usuário autenticado pode registrar movimentações.
- **Usuário desativado:** a cada requisição o token é conferido contra o banco. Se o usuário foi desativado, o token deixa de valer na hora (401), mesmo antes de expirar.
- O claim `sub` carrega o id do usuário, que é gravado como autor de cada movimentação.

## 📚 Biblioteca de validação e SemVer

A `Lib` é um projeto separado, em outro repositório, empacotado com `dotnet pack`. Os `.nupkg` de cada versão ficam no feed local `FeedNuGetLocal/`, versionado junto com o back-end. O `nuget.config` aponta para esse feed, e o `Core` consome a biblioteca por `PackageReference`, sem nenhuma referência ao código-fonte dela.

Como o nuget.org tem um pacote de outro autor também chamado `Lib`, o `nuget.config` usa *package source mapping*: o pacote `Lib` só pode vir do feed local, e os demais vêm do nuget.org.

| Versão | Mudança | Tipo SemVer |
|---|---|---|
| **1.0.0** | `ProductValidator`, `CategoryValidator`, `BarcodeValidator` | Versão inicial |
| **1.1.0** | Novo `TransactionValidator` | **MINOR**: funcionalidade nova, compatível |
| **1.2.0** | Novos `UserValidator`, `EmailValidator`, `PasswordValidator` | **MINOR**: funcionalidade nova, compatível |
| **2.0.0** | `TransactionType` removido do `TransactionValidator`; o tipo da movimentação passou a ser validado no domínio | **MAJOR**: muda a assinatura pública e quebra quem usava a versão anterior |

## 🌱 Inicialização

Na subida da API (`Program.cs`), antes de aceitar requisições:

1. **`SeedAdminAsync`**: cria o administrador definido em `AdminSeed:*`, se ainda não existir nenhum admin.
2. **`SeedSampleDataAsync`**: se `SampleData:Enabled` for `true` (só em Development) e o banco não tiver categorias, cria categorias, produtos e movimentações de exemplo.

Os dois seeds são idempotentes: reiniciar a API não duplica dados.
