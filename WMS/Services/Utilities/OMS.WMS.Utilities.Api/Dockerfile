#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["WMS/Services/Utilities/OMS.WMS.Utilities.Api/OMS.WMS.Utilities.Api.csproj", "WMS/Services/Utilities/OMS.WMS.Utilities.Api/"]
COPY ["WMS/Services/Utilities/OMS.WMS.Utilities.Service/OMS.WMS.Utilities.Service.csproj", "WMS/Services/Utilities/OMS.WMS.Utilities.Service/"]
COPY ["BuildingBlocks/BuildingBlocks.Infrastructure/BuildingBlocks.Infrastructure.csproj", "BuildingBlocks/BuildingBlocks.Infrastructure/"]
COPY ["BuildingBlocks/BuildingBlocks.Domain/BuildingBlocks.Domain.csproj", "BuildingBlocks/BuildingBlocks.Domain/"]
RUN dotnet restore "WMS/Services/Utilities/OMS.WMS.Utilities.Api/OMS.WMS.Utilities.Api.csproj"
COPY . .
WORKDIR "/src/WMS/Services/Utilities/OMS.WMS.Utilities.Api"
RUN dotnet build "OMS.WMS.Utilities.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OMS.WMS.Utilities.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OMS.WMS.Utilities.Api.dll"]