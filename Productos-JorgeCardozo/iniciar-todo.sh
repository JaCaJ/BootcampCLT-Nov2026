#!/usr/bin/env bash
set -euo pipefail

# Docker Compose: PostgreSQL y API local. Minikube: Seq y API de Kubernetes.
PROYECTO_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
cd "$PROYECTO_DIR"

PUERTO_SEQ="${PUERTO_SEQ:-8081}"
PUERTO_API_K8S="${PUERTO_API_K8S:-9090}"
[[ "$PUERTO_SEQ" =~ ^[0-9]+$ && "$PUERTO_API_K8S" =~ ^[0-9]+$ ]] \
  || { printf 'Los puertos deben ser numéricos.\n' >&2; exit 1; }
ESTADO_DIR="$PROYECTO_DIR/.run"
mkdir -p "$ESTADO_DIR"

mensaje() { printf '\n==> %s\n' "$*"; }
error() { printf 'Error: %s\n' "$*" >&2; exit 1; }
k() { minikube kubectl -- --context=minikube "$@"; }

for comando in docker minikube curl jq tmux; do
  command -v "$comando" >/dev/null 2>&1 || error "Falta $comando en PATH."
done
docker compose version >/dev/null 2>&1 || error 'Docker Compose no está disponible.'

esperar_http() {
  local url="$1" etiqueta="$2" intentos="${3:-60}"
  local i
  for ((i=0; i<intentos; i++)); do
    if curl --fail --silent --show-error --max-time 3 "$url" -o /dev/null 2>/dev/null; then
      return 0
    fi
    sleep 2
  done
  error "$etiqueta no responde en $url. Revisa los logs en $ESTADO_DIR."
}

iniciar_tunel() {
  local nombre="$1" namespace="$2" servicio="$3" puerto_local="$4" puerto_remoto="$5" url="$6"
  local sesion="productos-jc-$nombre" logfile="$ESTADO_DIR/$nombre.log" comando intento i

  if tmux has-session -t "=$sesion" 2>/dev/null; then
    if curl --fail --silent --max-time 3 "$url" -o /dev/null 2>/dev/null; then
      mensaje "Túnel $nombre ya activo en tmux ($sesion)."
      return 0
    fi
    tmux kill-session -t "=$sesion"
  fi

  # Si el puerto está ocupado, evitamos presentar otro servicio como propio.
  if (echo >"/dev/tcp/127.0.0.1/$puerto_local") 2>/dev/null; then
    error "El puerto $puerto_local está ocupado. Libéralo o define otro puerto para $nombre."
  fi

  # Un pod puede reiniciarse mientras se abre el túnel y kubectl termina.
  for ((intento=1; intento<=5; intento++)); do
    printf -v comando '%q ' minikube kubectl -- --context=minikube port-forward \
      --namespace "$namespace" --address 127.0.0.1 \
      "service/$servicio" "$puerto_local:$puerto_remoto"
    tmux new-session -d -s "$sesion" "exec $comando > $(printf '%q' "$logfile") 2>&1"
    for ((i=0; i<20; i++)); do
      if curl --fail --silent --max-time 3 "$url" -o /dev/null 2>/dev/null; then
        return 0
      fi
      tmux has-session -t "=$sesion" 2>/dev/null || break
      sleep 1
    done
    tmux kill-session -t "=$sesion" 2>/dev/null || true
    sleep 2
  done
  error "$nombre no responde en $url. Revisa $logfile."
}

mensaje 'Comprobando Docker Desktop'
if ! docker info >/dev/null 2>&1; then
  if docker desktop --help >/dev/null 2>&1; then
    docker desktop start || error 'No se pudo iniciar Docker Desktop.'
    for ((i=0; i<60; i++)); do
      docker info >/dev/null 2>&1 && break
      sleep 2
    done
  fi
fi
docker info >/dev/null 2>&1 || error 'Docker no responde. Inicia Docker Desktop y vuelve a ejecutar este script.'

mensaje 'Iniciando PostgreSQL en Docker Compose'
docker compose up -d postgres

mensaje 'Iniciando Minikube'
minikube start
k get nodes >/dev/null

mensaje 'Desplegando Seq'
k apply -f k8s/seq/00-namespace.yaml
k apply -f k8s/seq/01-pvc.yaml
k apply -f k8s/seq/02-deployment.yaml
k apply -f k8s/seq/03-service.yaml
k rollout status --namespace logging deployment/seq --timeout=300s
iniciar_tunel seq logging seq-ui "$PUERTO_SEQ" 80 "http://127.0.0.1:$PUERTO_SEQ/"

mensaje 'Iniciando la API local con Serilog conectado a Seq'
SEQ_SERVER_URL="http://host.docker.internal:$PUERTO_SEQ" docker compose up --build -d api

mensaje 'Compilando y cargando la API en Minikube'
docker build --target final -t productos-api:local .
minikube image load productos-api:local

# La conexión de Kubernetes se deriva de la configuración efectiva de Compose.
# Nunca se imprime la contraseña ni se guarda en el repositorio.
config_compose="$(docker compose config --format json)"
db="$(jq -r '.services.postgres.environment.POSTGRES_DB' <<<"$config_compose")"
usuario="$(jq -r '.services.postgres.environment.POSTGRES_USER' <<<"$config_compose")"
password="$(jq -r '.services.postgres.environment.POSTGRES_PASSWORD' <<<"$config_compose")"
puerto_db="$(docker compose port postgres 5432 | awk -F: 'NR==1 {print $NF}')"
[[ -n "$db" && "$db" != null && -n "$usuario" && "$usuario" != null && -n "$password" && "$password" != null && "$puerto_db" =~ ^[0-9]+$ ]] \
  || error 'No se pudo obtener la configuración de PostgreSQL desde Docker Compose.'

secret_temporal="$(mktemp)"
chmod 600 "$secret_temporal"
trap 'rm -f "$secret_temporal"' EXIT
printf 'ConnectionStrings__Productos=Host=host.minikube.internal;Port=%s;Database=%s;Username=%s;Password=%s\n' \
  "$puerto_db" "$db" "$usuario" "$password" >"$secret_temporal"

mensaje 'Desplegando la API en Minikube'
k create secret generic productos-api-secret --from-env-file="$secret_temporal" \
  --dry-run=client -o yaml | k apply -f - >/dev/null
k apply -f k8s/configmap.yaml
k apply -f k8s/service.yaml
k apply -f k8s/deployment.yaml
k set image deployment/productos-api api=productos-api:local
k rollout restart deployment/productos-api >/dev/null
k rollout status deployment/productos-api --timeout=300s
iniciar_tunel api-k8s default productos-api "$PUERTO_API_K8S" 80 "http://127.0.0.1:$PUERTO_API_K8S/scalar/"

puerto_api_local="$(docker compose config --format json | jq -r '.services.api.ports[0].published')"
[[ "$puerto_api_local" =~ ^[0-9]+$ ]] || error 'No se pudo obtener el puerto de la API local.'

mensaje 'Verificando las dos API y Seq'
esperar_http "http://127.0.0.1:$puerto_api_local/scalar/" 'Scalar local'
esperar_http "http://127.0.0.1:$puerto_api_local/v1/api/productos" 'API local'
esperar_http "http://127.0.0.1:$PUERTO_API_K8S/v1/api/productos" 'API en Minikube'
esperar_http "http://127.0.0.1:$PUERTO_SEQ/" 'Seq'

printf '\nTodo listo:\n'
printf '  Scalar (Docker):   http://localhost:%s/scalar/\n' "$puerto_api_local"
printf '  Scalar (Minikube): http://localhost:%s/scalar/\n' "$PUERTO_API_K8S"
printf '  Seq:               http://localhost:%s/\n' "$PUERTO_SEQ"
printf '  Túneles tmux:     productos-jc-seq y productos-jc-api-k8s\n'
printf '  Logs de túneles:  %s\n' "$ESTADO_DIR"
