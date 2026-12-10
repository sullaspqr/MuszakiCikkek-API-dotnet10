
# BUILD STAGE
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY *.csproj ./
RUN dotnet restore MuszakiCikkTipusok.csproj

COPY . .

RUN dotnet publish MuszakiCikkTipusok.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# RUNTIME STAGE
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

# Képek könyvtárának létrehozása
RUN mkdir -p /app/Images

ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["sh", "-c", "dotnet MuszakiCikkTipusok.dll --urls http://0.0.0.0:${PORT:-10000}"]

