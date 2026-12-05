FROM mcr.microsoft.com/dotnet/sdk:8.0-bookworm-slim AS compilacion
WORKDIR /src
COPY . .
RUN dotnet publish Edison.Cliente/Edison.Cliente.csproj -c Release -o /app /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:8.0-bookworm-slim
WORKDIR /app
COPY --from=compilacion /app .
ENTRYPOINT ["dotnet", "Edison.Cliente.dll"]