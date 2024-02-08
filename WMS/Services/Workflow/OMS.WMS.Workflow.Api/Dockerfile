#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["WMS/Services/Workflow/OMS.WMS.Workflow.Api/OMS.WMS.Workflow.Api.csproj", "WMS/Services/Workflow/OMS.WMS.Workflow.Api/"]
COPY ["BuildingBlocks/BuildingBlocks.Infrastructure/BuildingBlocks.Infrastructure.csproj", "BuildingBlocks/BuildingBlocks.Infrastructure/"]
COPY ["BuildingBlocks/BuildingBlocks.Domain/BuildingBlocks.Domain.csproj", "BuildingBlocks/BuildingBlocks.Domain/"]
COPY ["WMS/Services/Approval/OMS.WMS.Approval.Domain/OMS.WMS.Approval.Domain.csproj", "WMS/Services/Approval/OMS.WMS.Approval.Domain/"]
COPY ["WMS/Services/Workflow/OMS.WMS.Workflow.Domain/OMS.WMS.Workflow.Domain.csproj", "WMS/Services/Workflow/OMS.WMS.Workflow.Domain/"]
RUN dotnet restore "WMS/Services/Workflow/OMS.WMS.Workflow.Api/OMS.WMS.Workflow.Api.csproj"
COPY . .
WORKDIR "/src/WMS/Services/Workflow/OMS.WMS.Workflow.Api"
RUN dotnet build "OMS.WMS.Workflow.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OMS.WMS.Workflow.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OMS.WMS.Workflow.Api.dll"]