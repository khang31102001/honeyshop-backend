# ================= BUILD STAGE =================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution
COPY *.sln .

# Copy csproj files into continainer
COPY HoneyShop.Api/*.csproj HoneyShop.Api/
COPY HoneyShop.Application/*.csproj HoneyShop.Application/
COPY HoneyShop.Domain/*.csproj HoneyShop.Domain/
COPY HoneyShop.Infrastructure/*.csproj HoneyShop.Infrastructure/

# Restore dependencies
RUN dotnet restore

# Copy everything
COPY . .

# Publish API
RUN dotnet publish HoneyShop.Api/HoneyShop.Api.csproj -c Release -o /app/publish /p:UseAppHost=false


# ================= RUNTIME STAGE =================
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "HoneyShop.Api.dll"]