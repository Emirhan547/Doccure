# Build
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

ARG PROJECT_FILE

COPY . .

RUN dotnet restore "$PROJECT_FILE"

RUN dotnet publish "$PROJECT_FILE" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app

USER root

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/* \
    && mkdir -p /var/doccure/data-protection \
    && chown -R app:app /var/doccure

COPY --chown=app:app --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV DOCCURE_DATA_PROTECTION_KEYS_PATH=/var/doccure/data-protection

EXPOSE 8080

USER app

ENTRYPOINT ["dotnet"]