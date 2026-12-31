FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy only .csproj files first to maximize dotnet restore layer caching
COPY src/SharedKernel.Domain/SharedKernel.Domain.csproj src/SharedKernel.Domain/
COPY src/SharedKernel.Application/SharedKernel.Application.csproj src/SharedKernel.Application/
COPY src/Whenio.Domain/Whenio.Domain.csproj src/Whenio.Domain/
COPY src/Whenio.Application/Whenio.Application.csproj src/Whenio.Application/
COPY src/Whenio.Infrastructure/Whenio.Infrastructure.csproj src/Whenio.Infrastructure/
COPY src/Whenio.Api/Whenio.Api.csproj src/Whenio.Api/

RUN dotnet restore src/Whenio.Api/Whenio.Api.csproj

COPY src/SharedKernel.Domain/ src/SharedKernel.Domain/
COPY src/SharedKernel.Application/ src/SharedKernel.Application/
COPY src/Whenio.Domain/ src/Whenio.Domain/
COPY src/Whenio.Application/ src/Whenio.Application/
COPY src/Whenio.Infrastructure/ src/Whenio.Infrastructure/
COPY src/Whenio.Api/ src/Whenio.Api/

RUN dotnet publish src/Whenio.Api/Whenio.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_HTTP_PORTS=8080 \
    DOTNET_EnableDiagnostics=0

COPY --from=build /app/publish .

USER $APP_UID
EXPOSE 8080

ENTRYPOINT ["dotnet", "Whenio.Api.dll"]
