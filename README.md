## Ejecutar la API y PostgreSQL con Docker

La solución .NET está en `Productos-JorgeCardozo/Productos.slnx` y agrupa las
cuatro capas. Se puede compilar desde esa carpeta con `dotnet build Productos.slnx`.

Desde `Productos-JorgeCardozo/`:

```bash
docker compose up --build -d
```

El servicio `api` ejecuta `dotnet watch` con el código montado desde esta carpeta.
Los cambios en archivos `.cs` se aplican al guardar, sin reconstruir la imagen.
Para ver la salida de compilación: `docker compose logs -f api`.
Si cambia el Dockerfile, volver a ejecutar `docker compose up --build -d`.

- POST de productos: <http://localhost:5162/v1/api/productos>
- Scalar: <http://localhost:5162/scalar>
- PostgreSQL: `localhost:5433`, base y usuario `productos`, contraseña de desarrollo `productos_dev`.

Ejemplo de inserción:

```bash
curl -i -X POST http://localhost:5162/v1/api/productos \
  -H 'Content-Type: application/json' \
  -d '{"nombre":"Cuaderno","precio":12,"stock":5}'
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
El POST guarda `nombre`, `precio` entero y `stock` mediante un comando CQRS y EF Core.
Devuelve `creadoEn` en UTC y `actualizadoEn` como `null` al crear. PostgreSQL
asigna `now()` a `actualizado_en` en cada `UPDATE` mediante un trigger. Si la
tabla anterior contiene precios con decimales, el SQL se detiene para evitar
cambiarlos por redondeo.
Las filas anteriores reciben la fecha de aplicación del SQL en `creadoEn`, porque
no existía una fecha de creación guardada.
