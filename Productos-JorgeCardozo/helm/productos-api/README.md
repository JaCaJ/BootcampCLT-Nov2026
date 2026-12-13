# Chart Helm de Productos.Api

Este chart adapta el de [BootcampCLTNoviembre](https://github.com/SebAdri/BootcampCLTNoviembre/tree/main/helm/bootcamp-api) a la API de productos. Instala `ConfigMap`, `Deployment` y `Service`; referencia un Secret de PostgreSQL creado por separado. El Service es `ClusterIP` y la imagen predeterminada es `docker.io/jacaj/productos-api:1.0`.

Los manifiestos estáticos de `k8s/` pueden seguir en el namespace `default`. Este chart se instala en `productos` para evitar conflictos de nombres. Ejecuta los comandos desde `Productos-JorgeCardozo/`.

## Preparar Minikube y el Secret

Instala [Helm](https://helm.sh/docs/intro/install/) si aún no tienes el comando `helm`. La imagen debe existir en Docker Hub y PostgreSQL debe estar disponible en el puerto configurado en `.env`.

```bash
docker compose up -d postgres
minikube start
minikube kubectl -- create namespace productos --dry-run=client -o yaml | minikube kubectl -- apply -f -
```

Si `k8s/secret.env` todavía no existe, copia `k8s/secret.env.example` y reemplaza `REEMPLAZAR` por la contraseña real. Verifica el puerto, la base y el usuario. El archivo está excluido de Git. Crea el Secret en el mismo namespace que el release:

```bash
minikube kubectl -- create secret generic productos-api-secret \
  --namespace productos \
  --from-env-file=k8s/secret.env --dry-run=client -o yaml | \
  minikube kubectl -- apply -f -
```

La clave `ConnectionStrings__Productos` del archivo configura `ConnectionStrings:Productos` en .NET. El host `host.minikube.internal` permite acceder al PostgreSQL publicado por Docker Compose en tu equipo.

## Instalar o actualizar

Para usar Serilog y Seq, instala [Seq en Minikube](../../k8s/seq/README.md)
y despliega una imagen compilada con la integración. La guía incluye los
comandos para construirla y cargarla en Minikube sin publicarla.

```bash
helm lint ./helm/productos-api
helm template productos-api ./helm/productos-api --namespace productos > /dev/null
helm upgrade --install productos-api ./helm/productos-api \
  --namespace productos \
  --wait --timeout 5m
```

Puedes cambiar la etiqueta, las réplicas o el tipo de Service con `--set-string image.tag=1.1`, `--set replicaCount=2` o `--set service.type=NodePort`. Los valores predeterminados están en `values.yaml`.

El chart envía logs a `http://seq.logging.svc.cluster.local:5341` por defecto.
Puedes cambiar ese destino con `--set-string configMap.seqServerUrl=http://otro-seq:5341`
o dejar el valor vacío para usar solo la consola. El nivel mínimo se configura
con `configMap.loggingDefault`. Si Seq requiere una clave de ingesta, agrega
`Seq__ApiKey` al Secret referenciado por el Deployment y reinicia los pods.

## Verificar y abrir la API

```bash
helm status productos-api --namespace productos
minikube kubectl -- get pods,services --namespace productos
minikube kubectl -- rollout status deployment/productos-api --namespace productos
minikube kubectl -- port-forward --namespace productos service/productos-api 9090:80
```

Mientras `port-forward` está abierto, visita <http://localhost:9090/scalar> o <http://localhost:9090/v1/api/productos>.

El chart admite `secret.create=true` y `secret.connectionString`, como el remoto, pero la instalación documentada usa un Secret creado fuera de Helm para evitar guardar la contraseña entre los valores del release.
