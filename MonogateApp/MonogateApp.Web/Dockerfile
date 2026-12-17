FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY MonogateApp.Shared/MonogateApp.Shared.csproj MonogateApp.Shared/
COPY MonogateApp.Web/MonogateApp.Web.csproj MonogateApp.Web/
RUN dotnet restore MonogateApp.Web/MonogateApp.Web.csproj

COPY MonogateApp.Shared/ MonogateApp.Shared/
COPY MonogateApp.Web/ MonogateApp.Web/
RUN dotnet publish MonogateApp.Web/MonogateApp.Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "MonogateApp.Web.dll"]