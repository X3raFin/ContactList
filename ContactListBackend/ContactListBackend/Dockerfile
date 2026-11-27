# Tworzymy własny Dockerfile, ponieważ nie korzystamy z gotowego obrazu z Docker Huba.
# Etap 1 (SDK): pobiera zależności przez dotnet restore i kompiluje aplikację.
# Etap 2 (runtime ASP.NET): uruchamia tylko skompilowaną aplikację, bez SDK i kodu źródłowego,
# jako zwykły użytkownik zamiast root.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ContactListBackend.csproj .
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "ContactListBackend.dll"]
