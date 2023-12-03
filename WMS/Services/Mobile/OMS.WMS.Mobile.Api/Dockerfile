#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["WMS/Services/Mobile/OMS.WMS.Mobile/OMS.WMS.Mobile.csproj", "WMS/Services/Mobile/OMS.WMS.Mobile/"]
RUN dotnet restore "./WMS/Services/Mobile/OMS.WMS.Mobile/./OMS.WMS.Mobile.csproj"
COPY . .
WORKDIR "/src/WMS/Services/Mobile/OMS.WMS.Mobile"
RUN dotnet build "./OMS.WMS.Mobile.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./OMS.WMS.Mobile.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OMS.WMS.Mobile.dll"]