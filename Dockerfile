# 1. Build stage
FROM mcr.microsoft.com/dotnet/nightly/sdk:10.0 AS build
WORKDIR /src

COPY *.csproj ./
RUN dotnet restore

COPY . .
RUN dotnet publish WebFenixActiveDirectory2026.csproj -c Release -o /app/publish


# 2. Runtime stage
FROM mcr.microsoft.com/dotnet/nightly/aspnet:10.0

WORKDIR /app

COPY --from=build /app/publish .


# 🔥 ВСТАНОВЛЮЄМО LDAP БІБЛІОТЕКИ
RUN apt-get update && apt-get install -y \
    ldap-utils \
    iputils-ping \
    netcat-openbsd \
    tzdata \
    && rm -rf /var/lib/apt/lists/*


ENV TZ=Europe/Kyiv

EXPOSE 8080

ENTRYPOINT ["dotnet", "WebFenixActiveDirectory2026.dll"]