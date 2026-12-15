## Ejecutar la API y PostgreSQL con Docker

Para iniciar de una vez Docker Compose (PostgreSQL y API), Minikube (Seq y API),
los túneles locales y comprobar los enlaces, ejecutar desde la raíz del repo:

```bash
./Productos-JorgeCardozo/iniciar-todo.sh
```

El script necesita Docker Desktop, Minikube, `curl`, `jq` y `tmux`. Puede tardar varios
minutos la primera vez porque construye y carga la imagen local de la API. Al
terminar muestra las URLs de Scalar en Docker (`localhost:5162` por defecto),
Scalar en Minikube (`localhost:9090`) y Seq (`localhost:8081`). Se puede volver
a ejecutar para actualizar el despliegue. Los túneles `port-forward` quedan
activos en sesiones de `tmux` llamadas `productos-jc-seq` y
`productos-jc-api-k8s`; sus logs están en `Productos-JorgeCardozo/.run/`.


Para desplegar la API en Minikube con una imagen de Docker Hub, seguir la
[guía de Kubernetes](Productos-JorgeCardozo/k8s/README.md).

Para desplegar Seq en Minikube y consultar los logs estructurados de Productos.Api,
seguir el [ejercicio de Serilog y Seq](Productos-JorgeCardozo/k8s/seq/README.md).

La solución .NET está en `Productos-JorgeCardozo/Productos.slnx` y agrupa las
cuatro capas. Se puede compilar desde esa carpeta con `dotnet build Productos.slnx`.

Desde `Productos-JorgeCardozo/`:

```bash
docker compose up --build -d
```

El servicio `api` ejecuta `dotnet watch` con el código montado desde esta carpeta.
Al guardar archivos `.cs`, reinicia la API sin reconstruir la imagen.
Para ver la salida de compilación: `docker compose logs -f api`.
Si cambia el Dockerfile, volver a ejecutar `docker compose up --build -d`.

- POST de productos: <http://localhost:5162/v1/api/productos>. Devuelve `201` y la URL del producto creado en la cabecera `Location`.
- GET de productos: <http://localhost:5162/v1/api/productos> (admite `?search=texto`)
- GET de producto por ID: `http://localhost:5162/v1/api/productos/{id}`. Devuelve `200` con el producto o `404` si no existe.
- PUT de producto: `http://localhost:5162/v1/api/productos/{id}`
- PATCH de producto: `http://localhost:5162/v1/api/productos/{id}`. Acepta uno o más de los campos del PUT. Por ejemplo, `{"stock": 0}` modifica solo el stock. Devuelve `200` con el producto actualizado, `400` si el cuerpo está vacío, contiene campos inválidos o el nombre ya está en uso, y `404` si el producto no existe.
- DELETE de producto: `http://localhost:5162/v1/api/productos/{id}`. Elimina el producto y devuelve `204` sin cuerpo. Si el ID no existe, devuelve `404`.
- Scalar: <http://localhost:5162/scalar>
- PostgreSQL: `localhost:5433`, base y usuario `productos`, contraseña de desarrollo `productos_dev`.

Ejemplo de inserción:

```bash
curl -i -X POST http://localhost:5162/v1/api/productos \
  -H 'Content-Type: application/json' \
  -d '{"nombre":"Cuaderno","precio":12,"stock":5,"stockMinimo":50}'
```

El esquema se administra con migraciones de EF Core. La API las aplica al
iniciarse y registra las aplicadas en `public.__EFMigrationsHistory`. La
migración inicial usa `Productos-JorgeCardozo/database/01_crear_productos.sql`;
también incorpora una tabla ya existente sin borrar sus filas. Por eso no
admite revertirse automáticamente: podría borrar datos anteriores. Para crear
una migración nueva desde `Productos-JorgeCardozo/`:

```bash
dotnet tool restore
ConnectionStrings__Productos='Host=localhost;Port=5433;Database=productos;Username=productos;Password=productos_dev' \
  dotnet ef migrations add NombreDeLaMigracion \
    --project src/Productos.Infrastructure \
    --startup-project src/Productos.Api \
    --output-dir Persistencia/Migraciones
```

Usar el puerto PostgreSQL configurado en `.env` si no es `5433`.

Se pueden cambiar los puertos y credenciales con las variables `PUERTO_API`,
`PUERTO_POSTGRES`, `POSTGRES_DB`, `POSTGRES_USER` y `POSTGRES_PASSWORD` en un archivo
`.env` dentro de `Productos-JorgeCardozo/`. La conexión interna de la API usa el
nombre de servicio `postgres` y llega en `ConnectionStrings:Productos`.
El POST guarda `nombre`, `precio` entero, `stock` y `stockMinimo` mediante un
comando CQRS y EF Core.
El GET usa una consulta CQRS: sin `search` devuelve todos los productos y con
`search` busca coincidencias parciales en el nombre sin distinguir mayúsculas.
Siempre responde `200` con una lista ordenada por `id`, vacía si no hay coincidencias.
Las consultas usan un almacén de lectura separado del repositorio de escritura y
proyectan directamente a DTOs sin seguimiento de entidades.
El POST valida nombre, precio, stock y stock mínimo con FluentValidation y devuelve
`400` para datos inválidos o un nombre ya existente, sin distinguir mayúsculas.
Un pipeline común ejecuta los validadores y registra la duración de comandos y consultas en nivel `Debug`.
Las operaciones con PostgreSQL reintentan fallos transitorios y devuelven `503` si
se agotan los reintentos.
El PUT reemplaza `nombre`, `precio`, `stock` y `stockMinimo` y devuelve `200` con
el producto actualizado. Devuelve `400` si falta un campo, tiene un valor inválido
o el nombre ya pertenece a otro producto; `404` si el `id` no existe. El POST
y el PUT no admiten nombres duplicados sin distinguir mayúsculas.
Devuelve `creadoEn` en UTC y `actualizadoEn` como `null` al crear. PostgreSQL
asigna `now()` a `actualizado_en` en cada `UPDATE` mediante un trigger. Si la
tabla anterior contiene precios con decimales, el SQL se detiene para evitar
cambiarlos por redondeo.
Las filas anteriores reciben la fecha de aplicación del SQL en `creadoEn`, porque
no existía una fecha de creación guardada.

Cada producto tiene su propio `stock_minimo` obligatorio y no negativo. El POST
devuelve `201` con una `advertencia` si `stock` es igual o menor a ese mínimo;
con stock `0`, indica que está agotado. La migración trasladó el valor de
`public.config` a los productos existentes y luego retiró esa tabla. Si no hay
una configuración anterior, las filas existentes reciben `50` como valor de
transición. Los productos nuevos deben enviar su propio mínimo. Para cambiar
el mínimo de un producto:

```sql
UPDATE public.productos SET stock_minimo = 30 WHERE id = 1;
```

En futuros despliegues con Helm, cada entorno usa su conexión a PostgreSQL.
El mínimo corresponde a cada producto y viaja en la solicitud, no en una
variable global del entorno.

## CI/CD con GitHub Actions

El workflow [CI/CD de Productos API](.github/workflows/ci-cd.yml) ejecuta CI en
cada pull request hacia `master`, en cada push a `master` y al iniciarlo
manualmente desde **Actions**. Restaura la solución con .NET 10, compila en
Release, ejecuta `helm lint` y `helm template`, y construye la imagen final
etiquetada con el SHA del commit.

En `master`, tras una CI exitosa, el trabajo de CD recibe esa misma imagen como
artefacto. Levanta Minikube y PostgreSQL temporales e instala la API con Helm.
En CI la API espera a que las migraciones terminen antes de abrir el puerto HTTP.
Si se agotan los reintentos de la migración, Kubernetes reinicia el contenedor.
El workflow comprueba que `GET /v1/api/productos` responda `200` con una lista
vacía y elimina el clúster al finalizar. El despliegue de prueba genera su propia
contraseña para PostgreSQL y usa el artefacto de Actions para transferir la
imagen entre trabajos. Para ver el resultado, abre los trabajos **Compilar y
validar** y **Desplegar en Minikube temporal** desde **Actions**.
