#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["WMS/Services/Retailer/OMS.WMS.Retailer.Api/OMS.WMS.Retailer.Api.csproj", "WMS/Services/Retailer/OMS.WMS.Retailer.Api/"]
COPY ["BuildingBlocks/BuildingBlocks.Infrastructure/BuildingBlocks.Infrastructure.csproj", "BuildingBlocks/BuildingBlocks.Infrastructure/"]
COPY ["BuildingBlocks/BuildingBlocks.Domain/BuildingBlocks.Domain.csproj", "BuildingBlocks/BuildingBlocks.Domain/"]
COPY ["WMS/Services/Retailer/OMS.WMS.Retailer.Service/OMS.WMS.Retailer.Service.csproj", "WMS/Services/Retailer/OMS.WMS.Retailer.Service/"]
COPY ["WMS/Services/Retailer/OMS.WMS.Retailer.Data/OMS.WMS.Retailer.Data.csproj", "WMS/Services/Retailer/OMS.WMS.Retailer.Data/"]
RUN dotnet restore "WMS/Services/Retailer/OMS.WMS.Retailer.Api/OMS.WMS.Retailer.Api.csproj"
COPY . .
WORKDIR "/src/WMS/Services/Retailer/OMS.WMS.Retailer.Api"
RUN dotnet build "OMS.WMS.Retailer.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OMS.WMS.Retailer.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OMS.WMS.Retailer.Api.dll"]