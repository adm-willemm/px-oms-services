#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["WMS/Services/Inventory/OMS.WMS.Inventory.Api/OMS.WMS.Inventory.Api.csproj", "WMS/Services/Inventory/OMS.WMS.Inventory.Api/"]
COPY ["BuildingBlocks/BuildingBlocks.Infrastructure/BuildingBlocks.Infrastructure.csproj", "BuildingBlocks/BuildingBlocks.Infrastructure/"]
COPY ["BuildingBlocks/BuildingBlocks.Domain/BuildingBlocks.Domain.csproj", "BuildingBlocks/BuildingBlocks.Domain/"]
COPY ["WMS/Services/Inventory/OMS.WMS.Inventory.Service/OMS.WMS.Inventory.Service.csproj", "WMS/Services/Inventory/OMS.WMS.Inventory.Service/"]
COPY ["WMS/Services/Inventory/OMS.WMS.Inventory.Data/OMS.WMS.Inventory.Data.csproj", "WMS/Services/Inventory/OMS.WMS.Inventory.Data/"]
RUN dotnet restore "./WMS/Services/Inventory/OMS.WMS.Inventory.Api/OMS.WMS.Inventory.Api.csproj"
COPY . .
WORKDIR "/src/WMS/Services/Inventory/OMS.WMS.Inventory.Api"
RUN dotnet build "./OMS.WMS.Inventory.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./OMS.WMS.Inventory.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OMS.WMS.Inventory.Api.dll"]