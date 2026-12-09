
# =========================
# Runtime
# =========================
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base

USER $APP_UID
WORKDIR /app

EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080


# =========================
# Build
# =========================
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

ARG BUILD_CONFIGURATION=Release

WORKDIR /src

# Copy project files first for better Docker layer caching
COPY ["API/API.csproj", "API/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]

# Restore dependencies
RUN dotnet restore "API/API.csproj"

# Copy the remaining source code
COPY . .

WORKDIR /src/API


# =========================
# Publish
# =========================
FROM build AS publish

ARG BUILD_CONFIGURATION=Release

RUN dotnet publish "API.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false \
    --no-restore


# =========================
# Final Production Image
# =========================
FROM base AS final

WORKDIR /app

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "API.dll"]
