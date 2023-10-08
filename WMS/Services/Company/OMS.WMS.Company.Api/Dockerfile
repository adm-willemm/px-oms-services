#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["WMS/Services/Retailer/OMS.WMS.Company.Api/OMS.WMS.Company.Api.csproj", "WMS/Services/Retailer/OMS.WMS.Company.Api/"]
COPY ["BuildingBlocks/BuildingBlocks.Infrastructure/BuildingBlocks.Infrastructure.csproj", "BuildingBlocks/BuildingBlocks.Infrastructure/"]
COPY ["BuildingBlocks/BuildingBlocks.Domain/BuildingBlocks.Domain.csproj", "BuildingBlocks/BuildingBlocks.Domain/"]
COPY ["WMS/Services/Retailer/OMS.WMS.Company.Service/OMS.WMS.Company.Service.csproj", "WMS/Services/Retailer/OMS.WMS.Company.Service/"]
COPY ["WMS/Services/Retailer/OMS.WMS.Company.Data/OMS.WMS.Company.Data.csproj", "WMS/Services/Retailer/OMS.WMS.Company.Data/"]
RUN dotnet restore "WMS/Services/Retailer/OMS.WMS.Company.Api/OMS.WMS.Company.Api.csproj"
COPY . .
WORKDIR "/src/WMS/Services/Retailer/OMS.WMS.Company.Api"
RUN dotnet build "OMS.WMS.Company.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OMS.WMS.Company.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OMS.WMS.Company.Api.dll"]