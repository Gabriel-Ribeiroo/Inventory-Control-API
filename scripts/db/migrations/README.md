# scripts/db/migrations/ef.sh

Atalho para os comandos do Entity Framework Core (`dotnet ef`) deste projeto.

O script já sabe onde fica cada coisa, então você não precisa passar `--project`, `--startup-project` nem `--output-dir`:

| O quê               | Onde                            |
|---------------------|---------------------------------|
| Startup project     | `src/API`                 |
| DbContext           | `src/Adapters/Out/Db`           |
| Migrations geradas  | `src/Adapters/Out/Db/Migrations` |
| Banco SQLite        | `src/API/inventory.db`     |

## Pré-requisitos

- .NET SDK 10
- Ferramenta `dotnet-ef`, instalada uma vez por máquina:

  ```bash
  dotnet tool install --global dotnet-ef
  ```

  Se já estiver instalada, mantenha na mesma versão dos pacotes do EF Core:

  ```bash
  dotnet tool update --global dotnet-ef
  ```

- Um terminal bash. No Windows, use o **Git Bash**. O script não roda no PowerShell nem no CMD.

## Como rodar

Abra o terminal na pasta da solução (onde está o `InventoryControl.slnx`) e chame o script:

```bash
scripts/db/migrations/ef.sh <comando> [argumentos] [opções]
```

Se aparecer `Permission denied`, dê permissão de execução uma vez:

```bash
chmod +x scripts/db/migrations/ef.sh
```

Ou rode chamando o bash diretamente: `bash scripts/db/migrations/ef.sh <comando>`.

O script descobre o próprio caminho, então também funciona a partir de outras pastas (ex.: `../scripts/db/migrations/ef.sh list` estando em `src`).

## Comandos

### `add <Nome>`

Cria uma nova migration com base nas mudanças feitas nas entidades e configurações.

```bash
scripts/db/migrations/ef.sh add InitialCreate
scripts/db/migrations/ef.sh add AddSkuToProduct
```

Use nomes em PascalCase que descrevam a mudança. A migration só é criada; para aplicá-la no banco, rode `update`.

### `update [Migration]`

Aplica no banco as migrations que ainda não foram aplicadas. Cria o arquivo `inventory.db` se ele não existir.

```bash
scripts/db/migrations/ef.sh update                  # aplica todas as pendentes
scripts/db/migrations/ef.sh update InitialCreate    # vai até essa migration (avança ou volta)
scripts/db/migrations/ef.sh update 0                # desfaz todas as migrations
```

### `remove`

Remove a última migration criada. Use quando você criou uma migration e ainda não aplicou, por exemplo para corrigir algo e gerar de novo.

```bash
scripts/db/migrations/ef.sh remove
scripts/db/migrations/ef.sh remove -f    # força a remoção mesmo se já foi aplicada
```

Se a migration já foi aplicada, o mais seguro é voltar o banco antes (`update <MigrationAnterior>`) e depois rodar `remove`.

### `list`

Lista todas as migrations e indica quais ainda estão pendentes no banco.

```bash
scripts/db/migrations/ef.sh list
```

### `script [De] [Para]`

Gera o SQL das migrations. O script é idempotente: pode ser executado mais de uma vez sem duplicar nada.

```bash
scripts/db/migrations/ef.sh script                              # SQL de todas as migrations, na tela
scripts/db/migrations/ef.sh script -o migrations.sql            # salva em arquivo
scripts/db/migrations/ef.sh script InitialCreate -o novas.sql   # só o que vem depois de InitialCreate
```

O caminho do `-o` é relativo à pasta de onde você chamou o script.

### `drop`

Apaga o banco de dados. Pede confirmação antes.

```bash
scripts/db/migrations/ef.sh drop
scripts/db/migrations/ef.sh drop -f    # sem confirmação
```

### `help`

```bash
scripts/db/migrations/ef.sh --help
```

## Opções

Valem para qualquer comando.

| Opção                  | Descrição                                                        |
|------------------------|------------------------------------------------------------------|
| `-c, --context <Nome>` | DbContext a usar. Só é necessário se existir mais de um.         |
| `-e, --env <Nome>`     | Ambiente da aplicação (`ASPNETCORE_ENVIRONMENT`), ex.: `Development`. |
| `-o, --output <Arq>`   | Arquivo de saída do comando `script`.                            |
| `-f, --force`          | `remove`: força a remoção. `drop`: não pede confirmação.         |
| `-v, --verbose`        | Mostra a saída detalhada do `dotnet ef`, útil para investigar erros. |
| `-h, --help`           | Mostra a ajuda.                                                  |

## Fluxo do dia a dia

1. Altere ou crie a entidade em `src/Core` e o mapeamento em `src/Adapters/Out/Db/Configurations`.
2. Crie a migration:

   ```bash
   scripts/db/migrations/ef.sh add NomeDaMudanca
   ```

3. Confira o arquivo gerado em `src/Adapters/Out/Db/Migrations`.
4. Aplique no banco:

   ```bash
   scripts/db/migrations/ef.sh update
   ```

Não edite o `inventory.db` na mão nem apague arquivos de migration já aplicados. Toda mudança no banco deve passar por uma migration.

## Por que o script roda a partir de `src/API`

A connection string é `Data Source=inventory.db`, um caminho relativo à pasta onde o processo roda. Quando você executa a API pelo Visual Studio, essa pasta é `src/API`. Se o `dotnet ef` rodasse a partir da raiz, ele criaria outro `inventory.db` lá, e a API usaria um banco sem as tabelas. O script entra em `src/API` antes de rodar qualquer comando para evitar isso.

## Problemas comuns

**`Unable to resolve service for type 'DbContextOptions<AppDbContext>'`**
O `AppDbContext` não está registrado na injeção de dependência. Confira se o `Program.cs` chama `builder.Services.AddDatabase(builder.Configuration);`.

**`Connection string 'DefaultConnection' not found`**
Falta a seção `ConnectionStrings:DefaultConnection` no `src/API/appsettings.json`, ou o ambiente passado em `-e` não tem essa configuração.

**`dotnet-ef não encontrado`**
Instale a ferramenta: `dotnet tool install --global dotnet-ef`. Depois feche e abra o terminal.

**`The Entity Framework tools version '...' is older than that of the runtime '...'`**
É só um aviso. Atualize com `dotnet tool update --global dotnet-ef`.

**`Build failed`**
O `dotnet ef` compila a solução antes de rodar. Corrija os erros de compilação primeiro (rode `dotnet build` para vê-los) ou use `-v` para mais detalhes.

**A API não enxerga as tabelas**
Provavelmente existe outro `inventory.db` criado fora de `src/API`, por um `dotnet ef` rodado sem o script. Apague o arquivo extra e rode `scripts/db/migrations/ef.sh update`.
