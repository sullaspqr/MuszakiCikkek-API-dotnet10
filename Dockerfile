
# BUILD STAGE
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Projektfájl másolása és függőségek visszaállítása
COPY *.csproj ./
RUN dotnet restore

# Forráskód másolása
COPY . .

# Release build és publikálás
RUN dotnet publish -c Release -o /app/publish --no-restore

# RUNTIME STAGE
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

ENTRYPOINT ["sh", "-c", "dotnet YourApi.dll --urls http://0.0.0.0:${PORT:-10000}"]
