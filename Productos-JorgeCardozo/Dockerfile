FROM mcr.microsoft.com/dotnet/sdk:10.0 AS dev
WORKDIR /src

ENV ASPNETCORE_HTTP_PORTS=9090 \
    DOTNET_USE_POLLING_FILE_WATCHER=1
EXPOSE 9090

CMD ["dotnet", "watch", "run", "--no-launch-profile"]

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restaurar antes de copiar el resto para reutilizar la cache de Docker.
COPY ["Productos-JorgeCardozo.csproj", "./"]
RUN dotnet restore "Productos-JorgeCardozo.csproj"

COPY . .
RUN dotnet publish "Productos-JorgeCardozo.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=9090
EXPOSE 9090

COPY --from=build /app/publish .
USER $APP_UID

ENTRYPOINT ["dotnet", "Productos-JorgeCardozo.dll"]
