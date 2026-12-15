#!/usr/bin/env bash
set -euo pipefail

perfil=${1:?Indica el perfil de Minikube}
archivo_imagen=${2:?Indica el archivo de imagen generado por CI}
imagen=${3:?Indica la imagen con su etiqueta de commit}
namespace=productos-ci
repositorio=${imagen%:*}
etiqueta=${imagen##*:}

cd -- "$(dirname -- "${BASH_SOURCE[0]}")/../.."

k() { minikube --profile "$perfil" kubectl -- --context "$perfil" "$@"; }

minikube --profile "$perfil" image load "$archivo_imagen"
k create namespace "$namespace"

password=$(openssl rand -hex 24)
if [[ ${GITHUB_ACTIONS:-} == true ]]; then
  printf '::add-mask::%s\n' "$password"
fi
k --namespace "$namespace" create secret generic postgres-ci \
  --from-literal="POSTGRES_PASSWORD=$password"
k --namespace "$namespace" create secret generic productos-api-secret \
  --from-literal="ConnectionStrings__Productos=Host=postgres;Port=5432;Database=productos;Username=productos;Password=$password"

k --namespace "$namespace" apply -f .github/ci/postgres.yaml
k --namespace "$namespace" rollout status deployment/postgres --timeout=180s

helm upgrade --install productos-api Productos-JorgeCardozo/helm/productos-api \
  --kube-context "$perfil" --namespace "$namespace" --wait --timeout 4m \
  --set-string "image.repository=$repositorio" \
  --set-string "image.tag=$etiqueta" \
  --set-string image.pullPolicy=Never \
  --set-string configMap.aspnetcoreEnvironment=Production \
  --set configMap.requireMigrationsOnStartup=true \
  --set-string configMap.seqServerUrl=

k --namespace "$namespace" rollout status deployment/productos-api --timeout=120s
imagen_desplegada=$(k --namespace "$namespace" get deployment productos-api \
  -o 'jsonpath={.spec.template.spec.containers[?(@.name=="api")].image}')
if [[ "$imagen_desplegada" != "$imagen" ]]; then
  printf 'Imagen esperada: %s. Imagen desplegada: %s.\n' "$imagen" "$imagen_desplegada" >&2
  exit 1
fi

ruta="/api/v1/namespaces/$namespace/services/http:productos-api:http/proxy/v1/api/productos"
for intento in {1..8}; do
  if k get --raw "$ruta" | jq -e 'type == "array" and length == 0' >/dev/null; then
    printf 'GET /v1/api/productos devolvió 200 con una lista vacía. Imagen: %s\n' "$imagen_desplegada"
    exit 0
  fi
  if (( intento < 8 )); then
    sleep 2
  fi
done
printf 'El listado de productos no respondió con la lista vacía esperada.\n' >&2
exit 1
