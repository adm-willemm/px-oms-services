#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["WMS/Services/Workflow/OMS.WMS.Workflow.Api/OMS.WMS.Workflow.Api.csproj", "WMS/Services/Workflow/OMS.WMS.Workflow.Api/"]
COPY ["BuildingBlocks/BuildingBlocks.Infrastructure/BuildingBlocks.Infrastructure.csproj", "BuildingBlocks/BuildingBlocks.Infrastructure/"]
COPY ["BuildingBlocks/BuildingBlocks.Domain/BuildingBlocks.Domain.csproj", "BuildingBlocks/BuildingBlocks.Domain/"]
COPY ["WMS/Services/Workflow/OMS.WMS.Workflow.Service/OMS.WMS.Workflow.Service.csproj", "WMS/Services/Workflow/OMS.WMS.Workflow.Service/"]
COPY ["WMS/Services/Workflow/OMS.WMS.Workflow.Data/OMS.WMS.Workflow.Data.csproj", "WMS/Services/Workflow/OMS.WMS.Workflow.Data/"]
RUN dotnet restore "./WMS/Services/Workflow/OMS.WMS.Workflow.Api/./OMS.WMS.Workflow.Api.csproj"
COPY . .
WORKDIR "/src/WMS/Services/Workflow/OMS.WMS.Workflow.Api"
RUN dotnet build "./OMS.WMS.Workflow.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./OMS.WMS.Workflow.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OMS.WMS.Workflow.Api.dll"]