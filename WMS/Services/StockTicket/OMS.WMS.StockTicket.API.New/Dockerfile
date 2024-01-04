#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

#Depending on the operating system of the host machines(s) that will build or run the containers, the image specified in the FROM statement may need to be changed.
#For more information, please see https://aka.ms/containercompat

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["WMS/Services/StockTicket/OMS.WMS.StockTicket.API.New/OMS.WMS.StockTicket.API.New.csproj", "WMS/Services/StockTicket/OMS.WMS.StockTicket.API.New/"]
COPY ["WMS/Services/StockTicket/OMS.WMS.StockTicket.Service/OMS.WMS.StockTicket.Service.csproj", "WMS/Services/StockTicket/OMS.WMS.StockTicket.Service/"]
COPY ["BuildingBlocks/BuildingBlocks.Domain/BuildingBlocks.Domain.csproj", "BuildingBlocks/BuildingBlocks.Domain/"]
COPY ["BuildingBlocks/BuildingBlocks.Infrastructure/BuildingBlocks.Infrastructure.csproj", "BuildingBlocks/BuildingBlocks.Infrastructure/"]
COPY ["WMS/Services/StockTicket/OMS.WMS.StockTicket.Data/OMS.WMS.StockTicket.Data.csproj", "WMS/Services/StockTicket/OMS.WMS.StockTicket.Data/"]
RUN dotnet restore "WMS/Services/StockTicket/OMS.WMS.StockTicket.API.New/OMS.WMS.StockTicket.API.New.csproj"
COPY . .
WORKDIR "/src/WMS/Services/StockTicket/OMS.WMS.StockTicket.API.New"
RUN dotnet build "OMS.WMS.StockTicket.API.New.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OMS.WMS.StockTicket.API.New.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OMS.WMS.StockTicket.API.New.dll"]