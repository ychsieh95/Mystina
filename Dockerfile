FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Mystina/Mystina.csproj", "Mystina/"]
RUN dotnet restore "Mystina/Mystina.csproj"
COPY . .
WORKDIR "/src/Mystina"
RUN dotnet build "Mystina.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Mystina.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Mystina.dll"]