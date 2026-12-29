# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files first for better layer caching
COPY ["vettly.backend/Vettly.Web/Vettly.Web.csproj", "Vettly.Web/"]
COPY ["vettly.backend/Vettly.Service/Vettly.Service.csproj", "Vettly.Service/"]
COPY ["vettly.backend/Vettly.Interface/Vettly.Interface.csproj", "Vettly.Interface/"]
COPY ["vettly.backend/Vettly.Repository/Vettly.Repository.csproj", "Vettly.Repository/"]
COPY ["vettly.backend/Vettly.Data/Vettly.Data.csproj", "Vettly.Data/"]
COPY ["vettly.backend/Vettly.Entities/Vettly.Entities.csproj", "Vettly.Entities/"]
COPY ["vettly.backend/Vettly.Dto/Vettly.Dto.csproj", "Vettly.Dto/"]
COPY ["vettly.backend/Vettly.Validations/Vettly.Validations.csproj", "Vettly.Validations/"]
COPY ["vettly.backend/Vettly.Mapping/Vettly.Mapping.csproj", "Vettly.Mapping/"]
COPY ["vettly.backend/Vettly.Enums/Vettly.Enums.csproj", "Vettly.Enums/"]
COPY ["vettly.backend/Vettly.Utilities/Vettly.Utilities.csproj", "Vettly.Utilities/"]
COPY ["vettly.backend/Vettly.Common/Vettly.Common.csproj", "Vettly.Common/"]

# Restore dependencies
RUN dotnet restore "Vettly.Web/Vettly.Web.csproj"

# Copy everything else
COPY vettly.backend/. .

# Publish (restores + builds in one step)
WORKDIR /src/Vettly.Web
RUN dotnet publish -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Create non-root user for security
RUN groupadd --system --gid 1001 appgroup && \
    useradd --system --uid 1001 --gid appgroup --no-create-home appuser

COPY --from=build /app/publish .

# Set ownership
RUN chown -R appuser:appgroup /app

USER appuser

EXPOSE 8080

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "Vettly.Web.dll"]
