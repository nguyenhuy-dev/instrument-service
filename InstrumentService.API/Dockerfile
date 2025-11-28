# Optimized for Google Kubernetes Engine (GKE)
# Using Ubuntu Chiseled images for better GCP compatibility and security

# Runtime stage - Ubuntu Chiseled is smaller and more secure
FROM mcr.microsoft.com/dotnet/aspnet:9.0-noble-chiseled AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Build stage - using standard Ubuntu for build tools
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy only project files first for better layer caching
COPY ["InstrumentService.Domain/InstrumentService.Domain.csproj", "InstrumentService.Domain/"]
COPY ["InstrumentService.Application/InstrumentService.Application.csproj", "InstrumentService.Application/"]
COPY ["InstrumentService.Infrastructure/InstrumentService.Infrastructure.csproj", "InstrumentService.Infrastructure/"]
COPY ["InstrumentService.API/InstrumentService.API.csproj", "InstrumentService.API/"]

# Restore dependencies - this layer is cached unless project files change
RUN dotnet restore "./InstrumentService.API/InstrumentService.API.csproj" --ignore-failed-sources

# Copy the rest of the source code
COPY . .
WORKDIR "/src/InstrumentService.API"
RUN dotnet build "./InstrumentService.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Build and publish with optimizations for production
WORKDIR "/src/InstrumentService.API"
RUN dotnet publish "./InstrumentService.API.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false 

# Final stage - using Ubuntu Chiseled for minimal attack surface
FROM base AS final
WORKDIR /app

# Copy published files from build stage
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "InstrumentService.API.dll"]