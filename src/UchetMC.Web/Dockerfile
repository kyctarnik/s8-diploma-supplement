# Многоступенчатая сборка образа приложения АИС «УчётМЦ» (Blazor Server, .NET 8).
# Контекст сборки — корень репозитория (см. docker-compose.yml).

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Фиксация версии SDK (global.json) и восстановление пакетов по файлу проекта.
COPY global.json ./
COPY src/UchetMC.Web/UchetMC.Web.csproj src/UchetMC.Web/
RUN dotnet restore src/UchetMC.Web/UchetMC.Web.csproj

# Копирование исходников и публикация.
COPY src/ src/
RUN dotnet publish src/UchetMC.Web/UchetMC.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

# Образ исполнения.
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
EXPOSE 8080

ENTRYPOINT ["dotnet", "UchetMC.Web.dll"]
