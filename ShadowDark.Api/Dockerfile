FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env
WORKDIR /app
EXPOSE 8080
EXPOSE 80

COPY ./ShadowDark.Api/ShadowDark.Api.csproj ./ShadowDark.Api/
COPY ./ShadowDark.Persistence/ShadowDark.Persistence.csproj ./ShadowDark.Persistence/
COPY ./ShadowDark.Core/ShadowDark.Core.csproj ./ShadowDark.Core/

RUN dotnet restore ./ShadowDark.Api/ShadowDark.Api.csproj

COPY . ./
RUN dotnet publish ./ShadowDark.Api/ShadowDark.Api.csproj -c Release -o /app/out

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build-env /app/out .

ENV ASPNETCORE_URLS=http://+:80
ENTRYPOINT ["dotnet", "ShadowDark.Api.dll"]
