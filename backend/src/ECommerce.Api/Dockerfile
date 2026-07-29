FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY backend/src/ECommerce.Domain/ECommerce.Domain.csproj src/ECommerce.Domain/
COPY backend/src/ECommerce.Application/ECommerce.Application.csproj src/ECommerce.Application/
COPY backend/src/ECommerce.Infrastructure/ECommerce.Infrastructure.csproj src/ECommerce.Infrastructure/
COPY backend/src/ECommerce.Api/ECommerce.Api.csproj src/ECommerce.Api/
COPY backend/tests/ECommerce.Tests/ECommerce.Tests.csproj tests/ECommerce.Tests/
RUN dotnet restore src/ECommerce.Api/ECommerce.Api.csproj

COPY backend/src src
RUN dotnet publish src/ECommerce.Api/ECommerce.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .

# Microsoft's .NET runtime images ship a non-root user pre-created at $APP_UID.
RUN chown -R $APP_UID /app
USER $APP_UID

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "ECommerce.Api.dll"]
