FROM mcr.microsoft.com/dotnet/sdk:8.0-bookworm-slim AS compilacion
WORKDIR /src
COPY . .
RUN dotnet publish Edison.ServidorDeEstadisticas/Edison.ServidorDeEstadisticas.csproj -c Release -o /app /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0-bookworm-slim
WORKDIR /app
COPY --from=compilacion /app .
EXPOSE 8085/tcp
ENTRYPOINT ["dotnet", "Edison.ServidorDeEstadisticas.dll"]
