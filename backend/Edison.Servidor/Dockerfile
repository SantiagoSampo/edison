FROM mcr.microsoft.com/dotnet/sdk:8.0-bookworm-slim AS compilacion
WORKDIR /src
COPY . .
RUN dotnet publish Edison.Servidor/Edison.Servidor.csproj -c Release -o /app /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0-bookworm-slim

# Fuentes y bibliotecas para la generación de comprobantes PDF en Linux.
RUN apt-get update \
    && apt-get install -y --no-install-recommends libfontconfig1 fonts-dejavu-core \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=compilacion /app .
EXPOSE 8082/tcp 8083/tcp 8084/tcp
ENTRYPOINT ["dotnet", "Edison.Servidor.dll"]