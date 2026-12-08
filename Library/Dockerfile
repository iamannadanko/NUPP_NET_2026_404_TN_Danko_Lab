# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj files and restore
COPY Library.Common/Library.Common.csproj Library.Common/
COPY Library.Infrastructure/Library.Infrastructure.csproj Library.Infrastructure/
COPY Library.REST/Library.REST.csproj Library.REST/
RUN dotnet restore Library.REST/Library.REST.csproj

# Copy everything else and publish
COPY Library.Common/ Library.Common/
COPY Library.Infrastructure/ Library.Infrastructure/
COPY Library.REST/ Library.REST/
WORKDIR /src/Library.REST
RUN dotnet publish Library.REST.csproj -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Library.REST.dll"]
