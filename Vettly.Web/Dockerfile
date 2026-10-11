# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files first for better layer caching
COPY ["Vettly.Web/Vettly.Web.csproj", "Vettly.Web/"]
COPY ["Vettly.Service/Vettly.Service.csproj", "Vettly.Service/"]
COPY ["Vettly.Interface/Vettly.Interface.csproj", "Vettly.Interface/"]
COPY ["Vettly.Repository/Vettly.Repository.csproj", "Vettly.Repository/"]
COPY ["Vettly.Data/Vettly.Data.csproj", "Vettly.Data/"]
COPY ["Vettly.Entities/Vettly.Entities.csproj", "Vettly.Entities/"]
COPY ["Vettly.Dto/Vettly.Dto.csproj", "Vettly.Dto/"]
COPY ["Vettly.Validations/Vettly.Validations.csproj", "Vettly.Validations/"]
COPY ["Vettly.Mapping/Vettly.Mapping.csproj", "Vettly.Mapping/"]
COPY ["Vettly.Enums/Vettly.Enums.csproj", "Vettly.Enums/"]
COPY ["Vettly.Utilities/Vettly.Utilities.csproj", "Vettly.Utilities/"]
COPY ["Vettly.Common/Vettly.Common.csproj", "Vettly.Common/"]

# Restore dependencies
RUN dotnet restore "Vettly.Web/Vettly.Web.csproj"

# Copy everything else
COPY . .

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