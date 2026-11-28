## Ejecutar la API y PostgreSQL con Docker

Desde `Productos-JorgeCardozo/`:

```bash
docker compose up --build -d
```

El servicio `api` ejecuta `dotnet watch` con el código montado desde esta carpeta.
Los cambios en archivos `.cs` se aplican al guardar, sin reconstruir la imagen.
Para ver la salida de compilación: `docker compose logs -f api`.
Si cambia el Dockerfile, volver a ejecutar `docker compose up --build -d`.

- API: <http://localhost:5162/weatherforecast>
- Scalar: <http://localhost:5162/scalar>
- PostgreSQL: `localhost:5433`, base y usuario `productos`, contraseña de desarrollo `productos_dev`.

Se pueden cambiar los puertos y credenciales con las variables `API_PORT`,
`POSTGRES_PORT`, `POSTGRES_DB`, `POSTGRES_USER` y `POSTGRES_PASSWORD` en un archivo
`.env` dentro de `Productos-JorgeCardozo/`. La conexión interna de la API usa el
nombre de servicio `postgres` y llega en `ConnectionStrings:DefaultConnection`.
La API actual todavía no accede a la base de datos.
