# Serilog y Seq en Minikube

Productos.Api escribe logs estructurados en consola y los envía por lotes a Seq
cuando `Seq__ServerUrl` tiene un valor. El middleware HTTP registra el estado
final y la duración en `ElapsedMs`. Los estados `2xx` y `3xx` se registran como
`Information`, los `4xx` como `Warning` y los `5xx` como `Error`. El inicio
de cada solicitud, las trazas de CQRS y las solicitudes exitosas a Scalar y
OpenAPI se registran en `Debug`. Los comandos de creación, actualización
completa o parcial y eliminación registran un evento `Information` con
`ProductId` y `ProductName` después de guardar en PostgreSQL.
La API devuelve `X-Correlation-Id` y lo adjunta a los eventos de la solicitud.

La integración sigue el [ejemplo del bootcamp](https://github.com/SebAdri/BootcampCLTNoviembre#logging-estructurado-serilog--seq).

## 1. Desplegar Seq

Desde `Productos-JorgeCardozo/`, con Minikube activo, aplica los manifiestos. Seq
acepta su licencia de uso en el manifiesto y usa un volumen de 2 GiB para conservar
los eventos entre reinicios. La interfaz de esta práctica queda en un servicio
interno y se abre localmente mediante `port-forward`.

```bash
minikube kubectl -- apply -f k8s/seq/
minikube kubectl -- rollout status -n logging deployment/seq --timeout=240s
minikube kubectl -- port-forward -n logging svc/seq-ui 8081:80
```

Abre <http://localhost:8081> mientras el túnel esté activo.

### Enviar logs desde Docker Compose

La API de Docker Compose atiende en `localhost:5162` por defecto. En Docker
Desktop, con el túnel de Seq abierto, agrega `SEQ_SERVER_URL=http://host.docker.internal:8081`
al archivo `.env` y ejecuta `docker compose up -d --no-deps api` para cargar
la configuración. Las nuevas solicitudes de esa instancia aparecerán en Seq.

## 2. Actualizar la API en Minikube

Prepara PostgreSQL y el Secret con la [guía del chart](../../helm/productos-api/README.md).
Compila y carga una imagen con la integración en Minikube.

```bash
docker build --target final -t productos-api:serilog-seq .
minikube image load productos-api:serilog-seq
helm upgrade --install productos-api ./helm/productos-api \
  --namespace productos --reset-then-reuse-values --wait --timeout 5m \
  --set-string image.repository=productos-api \
  --set-string image.tag=serilog-seq
minikube kubectl -- port-forward -n productos svc/productos-api 9090:80
```

El chart y los manifiestos estáticos apuntan a
`http://seq.logging.svc.cluster.local:5341`. Para ejecutar la API con
`dotnet run` fuera del clúster, abre
`minikube kubectl -- port-forward -n logging svc/seq 5341:5341` y define
`Seq__ServerUrl=http://localhost:5341` en el entorno del proceso.

## 3. Generar los tres niveles

Con el túnel de la API abierto, estas solicitudes generan `200` (`Information`)
y `400` (`Warning`).

```bash
curl -i -H 'X-Correlation-Id: demo-seq' http://localhost:9090/v1/api/productos
curl -i -X POST http://localhost:9090/v1/api/productos \
  -H 'X-Correlation-Id: demo-seq' -H 'Content-Type: application/json' \
  -d '{"nombre":"","precio":-1,"stock":0,"stockMinimo":1}'
```

Para generar `503` (`Error`), ejecuta una copia temporal de la API con
una conexión inaccesible. La base de datos de la API principal sigue disponible.

```bash
minikube kubectl -- run productos-api-sin-db -n productos \
  --image=productos-api:serilog-seq --image-pull-policy=Never --restart=Never \
  --env='ConnectionStrings__Productos=Host=127.0.0.1;Port=1;Database=productos;Username=productos;Timeout=1' \
  --env='Seq__ServerUrl=http://seq.logging.svc.cluster.local:5341'
minikube kubectl -- logs -f -n productos pod/productos-api-sin-db
```

Cuando aparezca `Iniciando la API de Productos`, abre otro túnel y envía el GET
desde una terminal distinta.

```bash
minikube kubectl -- port-forward -n productos pod/productos-api-sin-db 9091:9090
```

```bash
curl -i -H 'X-Correlation-Id: demo-seq' http://localhost:9091/v1/api/productos
```

## 4. Consultar los eventos

En Seq, abre **Events** y usa este filtro para ver las tres solicitudes.

```text
Application = 'Productos.Api' and CorrelationId = 'demo-seq'
```

Agrega `and @Level = 'Warning'` para revisar la validación o
`and StatusCode >= 500` para revisar la excepción de conexión. Al expandir un
evento puedes ver `RequestMethod`, `RequestPath`, `ElapsedMs` y `ExceptionType`.
En el despliegue de Helm también aparecen `PodName`, `PodNamespace`, `NodeName`
y `PodIp`. La API omite los cuerpos y la cadena de consulta del log HTTP.

Cuando hayas comprobado el evento `503`, elimina el pod temporal.

```bash
minikube kubectl -- delete pod productos-api-sin-db -n productos
```
