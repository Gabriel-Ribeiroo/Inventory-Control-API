#!/usr/bin/env bash
#
# Atalho para os comandos do dotnet-ef deste projeto.
#
# Roda sempre a partir de src/API (startup project), para que o
# "Data Source=inventory.db" aponte para o mesmo arquivo usado pela API.

set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../../.." && pwd)"
STARTUP_DIR="$ROOT_DIR/src/API"
PROJECT="../Adapters"
MIGRATIONS_DIR="Out/Db/Migrations"

usage() {
  cat <<EOF
Uso: scripts/db/migrations/ef.sh <comando> [argumentos] [opções]

Comandos:
  add <Nome>            Cria uma nova migration em Adapters/$MIGRATIONS_DIR
  update [Migration]    Aplica as migrations pendentes no banco
                        (informe uma migration para voltar/avançar até ela; use 0 para desfazer todas)
  remove                Remove a última migration (se ainda não foi aplicada)
  list                  Lista as migrations e mostra quais estão aplicadas
  script [De] [Para]    Gera o SQL das migrations (idempotente) em stdout ou no arquivo de --output
  drop                  Apaga o banco de dados

Opções:
  -c, --context <Nome>  DbContext a usar (necessário só se houver mais de um)
  -e, --env <Nome>      Ambiente (ASPNETCORE_ENVIRONMENT), ex.: Development
  -o, --output <Arq>    Arquivo de saída do comando script
  -f, --force           remove: força a remoção; drop: não pede confirmação
  -v, --verbose         Mostra a saída detalhada do dotnet-ef
  -h, --help            Mostra esta ajuda

Exemplos:
  scripts/db/migrations/ef.sh add InitialCreate
  scripts/db/migrations/ef.sh update
  scripts/db/migrations/ef.sh update 0
  scripts/db/migrations/ef.sh script -o migrations.sql
  scripts/db/migrations/ef.sh add AddSkuToProduct -e Development -v
EOF
}

die() {
  echo "Erro: $*" >&2
  echo "Use 'scripts/db/migrations/ef.sh --help' para ver os comandos." >&2
  exit 1
}

if ! command -v dotnet-ef >/dev/null 2>&1 && ! dotnet ef --version >/dev/null 2>&1; then
  die "dotnet-ef não encontrado. Instale com: dotnet tool install --global dotnet-ef"
fi

[[ $# -eq 0 ]] && { usage; exit 1; }

COMMAND="$1"
shift

CONTEXT=""
OUTPUT=""
FORCE=false
VERBOSE=false
POSITIONAL=()

while [[ $# -gt 0 ]]; do
  case "$1" in
    -c|--context) [[ $# -ge 2 ]] || die "$1 precisa de um valor"; CONTEXT="$2"; shift 2 ;;
    -e|--env)     [[ $# -ge 2 ]] || die "$1 precisa de um valor"; export ASPNETCORE_ENVIRONMENT="$2"; shift 2 ;;
    -o|--output)  [[ $# -ge 2 ]] || die "$1 precisa de um valor"; OUTPUT="$2"; shift 2 ;;
    -f|--force)   FORCE=true; shift ;;
    -v|--verbose) VERBOSE=true; shift ;;
    -h|--help)    usage; exit 0 ;;
    -*)           die "opção desconhecida: $1" ;;
    *)            POSITIONAL+=("$1"); shift ;;
  esac
done

COMMON_ARGS=(--project "$PROJECT")
[[ -n "$CONTEXT" ]] && COMMON_ARGS+=(--context "$CONTEXT")
[[ "$VERBOSE" == true ]] && COMMON_ARGS+=(--verbose)

# O caminho de --output é relativo a quem chamou o script, não a src/API.
if [[ -n "$OUTPUT" && "$OUTPUT" != /* ]]; then
  OUTPUT="$PWD/$OUTPUT"
fi

cd "$STARTUP_DIR"

case "$COMMAND" in
  add)
    [[ ${#POSITIONAL[@]} -eq 1 ]] || die "informe o nome da migration. Ex.: scripts/db/migrations/ef.sh add InitialCreate"
    dotnet ef migrations add "${POSITIONAL[0]}" --output-dir "$MIGRATIONS_DIR" "${COMMON_ARGS[@]}"
    ;;
  update)
    [[ ${#POSITIONAL[@]} -le 1 ]] || die "update aceita no máximo uma migration"
    dotnet ef database update ${POSITIONAL[@]+"${POSITIONAL[@]}"} "${COMMON_ARGS[@]}"
    ;;
  remove)
    args=()
    [[ "$FORCE" == true ]] && args+=(--force)
    dotnet ef migrations remove ${args[@]+"${args[@]}"} "${COMMON_ARGS[@]}"
    ;;
  list)
    dotnet ef migrations list "${COMMON_ARGS[@]}"
    ;;
  script)
    [[ ${#POSITIONAL[@]} -le 2 ]] || die "script aceita no máximo duas migrations (De e Para)"
    args=(--idempotent)
    [[ -n "$OUTPUT" ]] && args+=(--output "$OUTPUT")
    dotnet ef migrations script ${POSITIONAL[@]+"${POSITIONAL[@]}"} "${args[@]}" "${COMMON_ARGS[@]}"
    ;;
  drop)
    if [[ "$FORCE" != true ]]; then
      read -r -p "Isso vai apagar o banco de dados. Continuar? [s/N] " answer
      [[ "$answer" =~ ^[sS]$ ]] || { echo "Cancelado."; exit 0; }
    fi
    dotnet ef database drop --force "${COMMON_ARGS[@]}"
    ;;
  -h|--help|help)
    usage
    ;;
  *)
    die "comando desconhecido: $COMMAND"
    ;;
esac
