FROM mcr.microsoft.com/dotnet/sdk:8.0-bookworm-slim AS compilacion
WORKDIR /src
COPY . .
RUN dotnet publish Edison.ServidorDeComprobantes/Edison.ServidorDeComprobantes.csproj -c Release -o /app /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:8.0-bookworm-slim

RUN apt-get update \
    && apt-get install -y --no-install-recommends libfontconfig1 fonts-dejavu-core \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=compilacion /app .
ENTRYPOINT ["dotnet", "Edison.ServidorDeComprobantes.dll"]