FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY MonogateApp.Shared/MonogateApp.Shared.csproj MonogateApp.Shared/
COPY MonogateApp.Api/MonogateApp.Api.csproj MonogateApp.Api/
RUN dotnet restore MonogateApp.Api/MonogateApp.Api.csproj

COPY MonogateApp.Shared/ MonogateApp.Shared/
COPY MonogateApp.Api/ MonogateApp.Api/
RUN dotnet publish MonogateApp.Api/MonogateApp.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "MonogateApp.Api.dll"]