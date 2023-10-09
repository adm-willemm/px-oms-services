#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["WMS/Services/UserProfile/OMS.WMS.UserProfile.Api/OMS.WMS.UserProfile.Api.csproj", "WMS/Services/UserProfile/OMS.WMS.UserProfile.Api/"]
COPY ["WMS/Services/UserProfile/OMS.WMS.UserProfile.Service/OMS.WMS.UserProfile.Service.csproj", "WMS/Services/UserProfile/OMS.WMS.UserProfile.Service/"]
COPY ["BuildingBlocks/BuildingBlocks.Infrastructure/BuildingBlocks.Infrastructure.csproj", "BuildingBlocks/BuildingBlocks.Infrastructure/"]
COPY ["BuildingBlocks/BuildingBlocks.Domain/BuildingBlocks.Domain.csproj", "BuildingBlocks/BuildingBlocks.Domain/"]
RUN dotnet restore "WMS/Services/UserProfile/OMS.WMS.UserProfile.Api/OMS.WMS.UserProfile.Api.csproj"
COPY . .
WORKDIR "/src/WMS/Services/UserProfile/OMS.WMS.UserProfile.Api"
RUN dotnet build "OMS.WMS.UserProfile.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OMS.WMS.UserProfile.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OMS.WMS.UserProfile.Api.dll"]