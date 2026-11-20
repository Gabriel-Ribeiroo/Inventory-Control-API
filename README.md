# 📦 Inventory Control API

API REST para **controle de estoque**: cadastro de categorias e produtos, registro de entradas e saídas de mercadoria e acompanhamento do estoque atual de cada item.

Trabalho da disciplina **Tópicos Framework**: biblioteca de validação própria (Class Library + xUnit + NuGet), API em ASP.NET Core com EF Core/SQLite e autenticação JWT.

## 👥 Integrantes

- Gabriel Ribeiro
<!-- Adicionar os demais integrantes do grupo -->

---

## 🏪 Cenário

Uma pequena empresa precisa saber **o que tem em estoque, quanto tem e quem movimentou**. O sistema permite:

- Organizar os produtos em **categorias** (Periféricos, Hardware, Escritório...).
- Cadastrar **produtos** com código de barras EAN-13, preço e **estoque mínimo**.
- Registrar **movimentações** de entrada (compra, devolução) e saída (venda, consumo). O estoque atual do produto é atualizado automaticamente a cada movimentação.
- Controlar o acesso por **perfil**: o administrador cadastra e altera; o operador registra movimentações.

### Regras de negócio

| # | Regra | Onde fica |
|---|---|---|
| RN1 | Uma saída **não pode deixar o estoque negativo** (retorna 409 com a quantidade disponível) | `Product.RemoveStock` |
| RN2 | **Produto inativo não pode ser movimentado** | `CreateTransactionUsecase` |
| RN3 | O estoque só muda por movimentação: cada entrada/saída é gravada **na mesma transação** que atualiza o estoque | `CreateTransactionUsecase` + `UnitOfWork` |
| RN4 | Duas movimentações simultâneas do mesmo produto não sobrescrevem o estoque: a segunda recebe 409 | `CurrentStock` como *concurrency token* (`ProductConfiguration`) |
| RN5 | Cada movimentação registra **quem** a fez (usuário do token) e **quando** | `TransactionsController` + `Transaction.Create` |
| RN6 | Só **Admin** cria/ativa/desativa categorias, produtos e usuários | `[Authorize(Roles = "Admin")]` nos controllers |
| RN7 | Um admin **não pode desativar a si mesmo** | `DeactivateUserUsecase` |
| RN8 | Usuário desativado perde o acesso **na hora**, mesmo com token ainda válido | `OnTokenValidated` em `API/DI/Auth.cs` |
| RN9 | Nada é apagado fisicamente: categorias, produtos e usuários são **desativados**, preservando o histórico | `Activate`/`Deactivate` no domínio |

---

## 🗂️ Mapeamento das entidades

| Entidade | Atributos | Regras de validação (`Lib`) | Relacionamentos |
|---|---|---|---|
| **Category** | `Id`, `Name`, `Description`, `IsActive` | Nome obrigatório, 3 a 50 caracteres · Descrição opcional, até 200 caracteres · Nome único (banco) | 1:N com **Product** |
| **Product** | `Id`, `Name`, `Barcode`, `Price`, `MinimumStock`, `CurrentStock`, `IsActive`, `CategoryId` | Nome obrigatório, 3 a 100 caracteres · Código de barras **EAN-13** válido (13 dígitos + dígito verificador) e único · Preço maior que zero, até 2 casas decimais · Estoque mínimo não negativo · Categoria obrigatória | N:1 com **Category** · 1:N com **Transaction** |
| **Transaction** | `Id`, `ProductId`, `UserId`, `Type`, `Quantity`, `Description`, `CreatedAt` | Produto obrigatório · Quantidade maior que zero · Observação opcional, até 200 caracteres · Tipo `Input` ou `Output` (domínio) | N:1 com **Product** · N:1 com **User** |
| **User** | `Id`, `Name`, `Email`, `PasswordHash`, `Role`, `IsActive` | Nome obrigatório, 3 a 50 caracteres · E-mail obrigatório, formato válido, até 320 caracteres, único · Senha de 8 a 128 caracteres (validada antes do hash) | 1:N com **Transaction** |

Diagrama completo e detalhes das camadas: [`docs/architecture.md`](docs/architecture.md).

---

## ✅ Onde cada requisito foi aplicado

| Req | Conceito | Onde |
|---|---|---|
| **R1** | Class Library | Projeto `InventoryControlValidation/Lib`: `ProductValidator`, `CategoryValidator`, `BarcodeValidator`, `TransactionValidator`, `UserValidator`, `EmailValidator`, `PasswordValidator`. Sem dependência de ASP.NET Core nem EF Core (`Lib.csproj`) |
| **R2** | Testes xUnit | Projeto `InventoryControlValidation/Tests`: 110 testes AAA, com `[Theory]` + `[InlineData]` (ex.: `BarcodeValidatorTest`, `ProductValidatorTest`). O back-end tem mais 116 testes em `tests/CoreT` |
| **R3** | NuGet + SemVer | Feed local `FeedNuGetLocal/` com **1.0.0, 1.1.0, 1.2.0 e 2.0.0** · `nuget.config` aponta para `./FeedNuGetLocal`, com *package source mapping* para o pacote `Lib` vir só desse feed · `src/Core/Core.csproj` usa `<PackageReference Include="Lib" Version="2.0.0" />` · Evolução de cada versão justificada no `InventoryControlValidation/CHANGELOG.md` (resumo em [`docs/architecture.md`](docs/architecture.md#-biblioteca-de-validação-e-semver)) · Tags `v1.0.0` a `v2.0.0` no repositório da biblioteca |
| **R4** | Web API + DI | Controllers em `src/Adapters/In/Controllers/*` · Regras nos usecases de `src/Core/Usecases/*` (papel dos *Services*) · Registro em `src/API/DI/Usecases.cs`, `Repositories.cs`, `Services.cs`, chamados no `Program.cs` · Injeção via `[FromServices]` |
| **R5** | EF Core Code First | `src/Adapters/Out/Db/AppDbContext.cs` (SQLite) · 4 entidades · 1:N `Category → Product`, `Product → Transaction`, `User → Transaction` (`Configurations/*`) · 4 migrations em `src/Adapters/Out/Db/Migrations` |
| **R6** | CRUD + status HTTP | `CategoryController`, `ProductsController`: **201** + `Location` (`CreatedAtAction`), **200**, **204** (activate/deactivate), **400** com mensagens da `Lib` e **404** via `ErrorHandlingMiddleware` · ⚠️ *Update e Delete pendentes* |
| **R7** | JWT | Login: `UserController.LoginAsync` → `LoginUsecase` → `JwtGenerator.Generate` · Validação e fallback policy em `src/API/DI/Auth.cs` (sem token → **401**) · Expiração em `Jwt:ExpirationMinutes` (60 min) |
| **R8** | Front-end Angular | ⚠️ *Repositório do front-end* |
| **R9** | Integração | CORS: `src/API/DI/Cors.cs` (`Cors:AllowedOrigins`) · Erros 400 no formato `{ code, message, errors[] }` para exibição na tela · Login, interceptor e guarda: ⚠️ *no front-end* |
| Extra | Seed | `SeedAdminUsecase` e `SeedSampleDataUsecase`, chamados em `src/API/DI/Seeds.cs` |
| Extra | Relatório | Produtos abaixo do estoque mínimo: `GET /api/products/low-stock` → `GetAllProductsWithLowStockUsecase` → `ProductRepository.GetAllWithLowStockAsync` (ordenado pelo maior déficit) |

---

## 🚀 Como executar

### Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- Ferramenta do EF Core (uma vez por máquina):
  ```bash
  dotnet tool install --global dotnet-ef
  ```

### Biblioteca de validação

Este repositório já traz os pacotes da biblioteca em `FeedNuGetLocal/`, e o `nuget.config` aponta para essa pasta. Basta clonar e rodar: **não é preciso baixar o código da biblioteca**.

O código-fonte e os testes da biblioteca ficam no repositório [InventoryControlValidationLib](https://github.com/Gabriel-Ribeiroo/InventoryControlValidationLib). Para rodar os testes dela:

```bash
git clone https://github.com/Gabriel-Ribeiroo/InventoryControlValidationLib.git
cd InventoryControlValidationLib
dotnet test
```

### Passo a passo

```bash
# 1. Testes do back-end
dotnet test

# 2. Banco de dados + API
cd src/API
dotnet ef database update
dotnet run
```

A API sobe em **http://localhost:5239**. Na primeira execução são criados o usuário administrador e os dados de exemplo (4 categorias, 9 produtos e 14 movimentações, com alguns produtos abaixo do estoque mínimo).

O banco fica em `src/API/inventory.db` e **sobrevive a reinícios**; os seeds não duplicam dados. Para começar do zero, apague o arquivo e rode `dotnet ef database update` de novo.

> Para criar ou aplicar migrations no dia a dia existe o atalho `scripts/db/migrations/ef.sh` (Git Bash). Veja [`scripts/db/migrations/README.md`](scripts/db/migrations/README.md).

### 🔑 Login padrão

| E-mail | Senha | Perfil |
|---|---|---|
| `admin@inventory.local` | `Admin@123` | Admin |

As credenciais e a chave do JWT ficam em `src/API/appsettings.Development.json`, usadas só no ambiente de desenvolvimento. No `appsettings.json` base elas estão vazias, então em produção a API não sobe sem configuração explícita.

> Se você tiver *user-secrets* configurados para este projeto, eles têm prioridade sobre o `appsettings.Development.json`. Use `dotnet user-secrets clear` (em `src/API`) para voltar ao login padrão.

---

## 🌐 Endpoints

Todos exigem `Authorization: Bearer <token>`, exceto o login. O arquivo `src/API/API.http` tem as chamadas prontas, incluindo casos de erro.

| Método | Rota | Perfil | Sucesso |
|---|---|---|---|
| `POST` | `/api/users/login` | público | 200 + token |
| `POST` | `/api/users/register` | Admin | 201 |
| `PATCH` | `/api/users/{id}/activate` · `/deactivate` | Admin | 204 |
| `GET` | `/api/categories` · `/api/categories/{id}` | autenticado | 200 |
| `POST` | `/api/categories` | Admin | 201 + Location |
| `PATCH` | `/api/categories/{id}/activate` · `/deactivate` | Admin | 204 |
| `GET` | `/api/products` · `/api/products/{id}` | autenticado | 200 |
| `GET` | `/api/products/low-stock` | autenticado | 200 |
| `POST` | `/api/products` | Admin | 201 + Location |
| `PATCH` | `/api/products/{id}/activate` · `/deactivate` | Admin | 204 |
| `GET` | `/api/transactions` · `/api/transactions/{id}` | autenticado | 200 |
| `POST` | `/api/transactions` | autenticado | 201 + Location |

### Formato de erro

```json
{
  "code": "VALIDATION_ERROR",
  "message": "Um ou mais erros de validação foram encontrados.",
  "errors": [
    "O nome deve ter entre 3 e 100 caracteres.",
    "O código de barras deve conter 13 dígitos."
  ]
}
```

| Status | Quando |
|---|---|
| 400 | Dados inválidos (mensagens da `Lib`) ou JSON malformado |
| 401 | Sem token, token inválido/expirado, usuário desativado ou login incorreto |
| 403 | Usuário autenticado sem o perfil exigido |
| 404 | Id inexistente |
| 409 | Estoque insuficiente, produto inativo ou alteração concorrente |

---

## 🚧 Pendências

- [ ] **Update e Delete** de categorias e produtos (R6)
- [ ] **500 em entradas do usuário**: criar categoria com nome repetido, produto com código de barras repetido ou produto com `categoryId` inexistente hoje retorna 500 em vez de 400/404/409
- [ ] Front-end Angular (R8, R9)
