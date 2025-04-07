#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
RUN apt-get update
WORKDIR /app
EXPOSE 80
EXPOSE 443
COPY ["WMS/Services/FleetManagement/OMS.WMS.FleetManagement.Api/wwwroot/Rotativa/wkhtmltox_0.12.6.1-2.bullseye_amd64.deb", "./wkhtmltox_0.12.6.1-2.bullseye_amd64.deb"]
RUN apt  -y install ./wkhtmltox_0.12.6.1-2.bullseye_amd64.deb 
RUN mkdir -p /app/wwwroot/Rotativa/
RUN cp -r /usr/local/bin/wkhtmltoimage /app/wwwroot/Rotativa/wkhtmltoimage
RUN cp -r /usr/local/bin/wkhtmltopdf /app/wwwroot/Rotativa/wkhtmltopdf


FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["WMS/Services/FleetManagement/OMS.WMS.FleetManagement.Api/OMS.WMS.FleetManagement.Api.csproj", "WMS/Services/FleetManagement/OMS.WMS.FleetManagement.Api/"]
COPY ["BuildingBlocks/BuildingBlocks.Domain/BuildingBlocks.Domain.csproj", "BuildingBlocks/BuildingBlocks.Domain/"]
COPY ["BuildingBlocks/BuildingBlocks.Infrastructure/BuildingBlocks.Infrastructure.csproj", "BuildingBlocks/BuildingBlocks.Infrastructure/"]
COPY ["WMS/Services/FleetManagement/OMS.WMS.FleetManagement.Service/OMS.WMS.FleetManagement.Service.csproj", "WMS/Services/FleetManagement/OMS.WMS.FleetManagement.Service/"]
COPY ["WMS/Services/FleetManagement/OMS.WMS.FleetManagement.Data/OMS.WMS.FleetManagement.Data.csproj", "WMS/Services/FleetManagement/OMS.WMS.FleetManagement.Data/"]
RUN dotnet restore "./WMS/Services/FleetManagement/OMS.WMS.FleetManagement.Api/./OMS.WMS.FleetManagement.Api.csproj"
COPY . .
WORKDIR "/src/WMS/Services/FleetManagement/OMS.WMS.FleetManagement.Api"
RUN dotnet build "./OMS.WMS.FleetManagement.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./OMS.WMS.FleetManagement.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OMS.WMS.FleetManagement.Api.dll"]