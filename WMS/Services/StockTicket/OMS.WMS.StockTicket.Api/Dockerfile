#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["WMS/Services/StockTicket/OMS.WMS.StockTicket.Api/OMS.WMS.StockTicket.Api.csproj", "WMS/Services/StockTicket/OMS.WMS.StockTicket.Api/"]
COPY ["WMS/Services/StockTicket/OMS.WMS.StockTicket.Service/OMS.WMS.StockTicket.Service.csproj", "WMS/Services/StockTicket/OMS.WMS.StockTicket.Service/"]
COPY ["BuildingBlocks/BuildingBlocks.Domain/BuildingBlocks.Domain.csproj", "BuildingBlocks/BuildingBlocks.Domain/"]
COPY ["BuildingBlocks/BuildingBlocks.Infrastructure/BuildingBlocks.Infrastructure.csproj", "BuildingBlocks/BuildingBlocks.Infrastructure/"]
COPY ["WMS/Services/StockTicket/OMS.WMS.StockTicket.Data/OMS.WMS.StockTicket.Data.csproj", "WMS/Services/StockTicket/OMS.WMS.StockTicket.Data/"]
RUN dotnet restore "WMS/Services/StockTicket/OMS.WMS.StockTicket.Api/OMS.WMS.StockTicket.Api.csproj"
COPY . .
WORKDIR "/src/WMS/Services/StockTicket/OMS.WMS.StockTicket.Api"
RUN dotnet build "OMS.WMS.StockTicket.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OMS.WMS.StockTicket.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OMS.WMS.StockTicket.Api.dll"]