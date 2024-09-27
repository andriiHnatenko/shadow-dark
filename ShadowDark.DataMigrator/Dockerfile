FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env
WORKDIR /app

COPY ./ShadowDark.DataMigrator/ShadowDark.DataMigrator.csproj ./ShadowDark.DataMigrator/
COPY ./ShadowDark.Persistence/ShadowDark.Persistence.csproj ./ShadowDark.Persistence/
COPY ./ShadowDark.Core/ShadowDark.Core.csproj ./ShadowDark.Core/

RUN dotnet restore ./ShadowDark.DataMigrator/ShadowDark.DataMigrator.csproj

COPY . ./
RUN dotnet publish ./ShadowDark.DataMigrator/ShadowDark.DataMigrator.csproj -c Release -o /app/out

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build-env /app/out .

ENTRYPOINT ["dotnet", "ShadowDark.DataMigrator.dll"]
