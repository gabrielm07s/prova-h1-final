# prova-h1

API .NET 8 em camadas (Domain, Infra, Service, API) com SQLite.

## Requisitos
- .NET SDK 8
- VS Code com C# Dev Kit

## Uso
```
dotnet restore Uniaraxa.sln
dotnet build Uniaraxa.sln --no-restore
dotnet run --project Uniaraxa.API --no-restore
```

Sem internet: `dotnet restore Uniaraxa.sln --configfile NuGet.Config -p:NuGetAudit=false`.

No VS Code: F5 roda o perfil `Uniaraxa.API`. Swagger em http://localhost:5080/swagger, diagnóstico em http://localhost:5080/health.

Para recriar o banco, pare a API e apague `Uniaraxa.API/prova.db`.
