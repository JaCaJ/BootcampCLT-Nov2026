# Desplegar Productos.Api en Minikube con Docker Hub

Estos manifiestos están adaptados de los `k8s/` de
[BootcampCLTNoviembre](https://github.com/SebAdri/BootcampCLTNoviembre).
Despliegan **la API** en Minikube. PostgreSQL sigue ejecutándose con Docker
Compose en el equipo anfitrión y se accede desde el pod mediante
`host.minikube.internal`. El `Service` es `NodePort` para poder abrirlo con
`minikube service productos-api --url`.

Ejecutar los comandos desde `Productos-JorgeCardozo/`.

Para enviar los logs de la API a Seq, seguir la [guía de observabilidad](seq/README.md).
Estos manifiestos usan la misma URL de ingesta por defecto que el chart Helm.
Actualizar la etiqueta de `k8s/deployment.yaml` al publicar la imagen con Serilog.

## 1. Publicar la imagen

El repositorio de Docker Hub debe ser **público**. Iniciar sesión y publicar
desde la cuenta local, sin `sudo`: Docker Desktop usa el contexto
`desktop-linux` y las credenciales de `sudo` se guardan por separado.

```bash
docker login
docker build --target final -t jacaj/productos-api:1.0 .
docker push jacaj/productos-api:1.0
```

El manifiesto `k8s/deployment.yaml` ya usa la imagen
`docker.io/jacaj/productos-api:1.0`.
No usar la imagen `productos-jorgecardozo-api` de Compose: esa imagen usa la
etapa de desarrollo con `dotnet watch`.

## 2. Preparar PostgreSQL y Minikube

```bash
docker compose up -d postgres
minikube start
minikube kubectl -- get nodes
```

No hace falta instalar `kubectl` por separado: `minikube kubectl --` usa la
versión compatible con el clúster. La base de datos se publica en el puerto
`PUERTO_POSTGRES` de `.env` (actualmente `5434`). El puerto `5432` de Compose
solo se usa dentro de su red.

## 3. Crear el Secret de conexión

```bash
cp k8s/secret.env.example k8s/secret.env
```

Editar `k8s/secret.env`: reemplazar `REEMPLAZAR` por la contraseña real de
PostgreSQL y verificar puerto, base y usuario. El archivo `secret.env` está
excluido de Git y del contexto de Docker. Crear o actualizar el Secret:

```bash
minikube kubectl -- create secret generic productos-api-secret \
  --from-env-file=k8s/secret.env --dry-run=client -o yaml | \
  minikube kubectl -- apply -f -
```

El nombre de la variable `ConnectionStrings__Productos` corresponde a
`ConnectionStrings:Productos` en .NET. No copiar el `secret.yaml` del repo
remoto: sus valores pertenecen a otra base de datos.

## 4. Aplicar los manifiestos

```bash
minikube kubectl -- apply -f k8s/configmap.yaml
minikube kubectl -- apply -f k8s/service.yaml
minikube kubectl -- apply -f k8s/deployment.yaml
minikube kubectl -- rollout status deployment/productos-api --timeout=120s
minikube kubectl -- get pods,services
```

Obtener la URL de la API:

```bash
minikube service productos-api --url
```

Abrir `<URL>/scalar` para Scalar o consultar `<URL>/v1/api/productos`. En
algunos sistemas `minikube service --url` mantiene un túnel abierto; dejar esa
terminal abierta mientras se usa la URL.

## Verificación y cambios posteriores

```bash
minikube kubectl -- logs deployment/productos-api --tail=100
minikube kubectl -- describe pod -l app.kubernetes.io/name=productos-api
```

Si aparece `ImagePullBackOff`, revisar que el repositorio de Docker Hub sea
público y que usuario y etiqueta de la imagen coincidan. Si la API responde
`503`, verificar que PostgreSQL esté ejecutándose, que el puerto de
`k8s/secret.env` coincida con `.env` y que Minikube alcance
`host.minikube.internal`.

Para publicar una versión nueva, construir y subir una etiqueta nueva (por
ejemplo `1.1`), cambiar `image` en `k8s/deployment.yaml` y volver a aplicarlo.
Si se actualiza el Secret, reiniciar el Deployment para cargar las nuevas
variables:

```bash
minikube kubectl -- rollout restart deployment/productos-api
```
