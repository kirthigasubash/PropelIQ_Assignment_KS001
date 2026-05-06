# ── Build stage ───────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["PropelIQ.Api/PropelIQ.Api.csproj", "PropelIQ.Api/"]
RUN dotnet restore "PropelIQ.Api/PropelIQ.Api.csproj"

COPY . .
WORKDIR "/src/PropelIQ.Api"
RUN dotnet publish "PropelIQ.Api.csproj" \
    --configuration Release \
    --no-restore \
    --output /app/publish

# ── Runtime stage ─────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Non-root user for least-privilege (OWASP A05)
RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PropelIQ.Api.dll"]
