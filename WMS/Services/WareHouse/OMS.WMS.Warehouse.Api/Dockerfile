#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["WMS/Services/WareHouse/OMS.WMS.Warehouse.Api/OMS.WMS.Warehouse.Api.csproj", "WMS/Services/WareHouse/OMS.WMS.Warehouse.Api/"]
COPY ["WMS/Services/WareHouse/OMS.WMS.WareHouse.Service/OMS.WMS.WareHouse.Service.csproj", "WMS/Services/WareHouse/OMS.WMS.WareHouse.Service/"]
COPY ["BuildingBlocks/BuildingBlocks.Infrastructure/BuildingBlocks.Infrastructure.csproj", "BuildingBlocks/BuildingBlocks.Infrastructure/"]
COPY ["BuildingBlocks/BuildingBlocks.Domain/BuildingBlocks.Domain.csproj", "BuildingBlocks/BuildingBlocks.Domain/"]
COPY ["WMS/Services/WareHouse/OMS.WMS.Warehouse.Data/OMS.WMS.Warehouse.Data.csproj", "WMS/Services/WareHouse/OMS.WMS.Warehouse.Data/"]
RUN dotnet restore "WMS/Services/WareHouse/OMS.WMS.Warehouse.Api/OMS.WMS.Warehouse.Api.csproj"
COPY . .
WORKDIR "/src/WMS/Services/WareHouse/OMS.WMS.Warehouse.Api"
RUN dotnet build "OMS.WMS.Warehouse.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OMS.WMS.Warehouse.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OMS.WMS.Warehouse.Api.dll"]