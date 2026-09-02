FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Mystina.csproj", "."]
RUN dotnet restore "Mystina.csproj"
COPY . .
RUN dotnet publish "Mystina.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p /app/files/database /app/wwwroot/logs \
    && chown -R "$APP_UID:$APP_UID" /app/files/database /app/wwwroot/logs
USER $APP_UID
ENTRYPOINT ["dotnet", "Mystina.dll"]
