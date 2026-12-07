FROM mcr.microsoft.com/dotnet/sdk:10.0 AS desarrollo
WORKDIR /src

ENV ASPNETCORE_HTTP_PORTS=9090 \
    DOTNET_USE_POLLING_FILE_WATCHER=1
EXPOSE 9090

CMD ["dotnet", "watch", "--no-hot-reload", "--project", "src/Productos.Api/Productos.Api.csproj", "run", "--no-launch-profile"]

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS compilacion
WORKDIR /src

# Restaurar antes de copiar el resto para reutilizar la cache de Docker.
COPY ["Directory.Build.props", "Directory.Packages.props", "./"]
COPY ["src/Productos.Domain/Productos.Domain.csproj", "src/Productos.Domain/"]
COPY ["src/Productos.Application/Productos.Application.csproj", "src/Productos.Application/"]
COPY ["src/Productos.Infrastructure/Productos.Infrastructure.csproj", "src/Productos.Infrastructure/"]
COPY ["src/Productos.Api/Productos.Api.csproj", "src/Productos.Api/"]
RUN dotnet restore "src/Productos.Api/Productos.Api.csproj"

COPY . .
RUN dotnet publish "src/Productos.Api/Productos.Api.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    -m:1 \
    -p:BuildInParallel=false \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=9090
EXPOSE 9090

COPY --from=compilacion /app/publish .
USER $APP_UID

ENTRYPOINT ["dotnet", "Productos.Api.dll"]
