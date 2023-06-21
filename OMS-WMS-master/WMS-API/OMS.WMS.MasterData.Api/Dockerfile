#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

#Depending on the operating system of the host machines(s) that will build or run the containers, the image specified in the FROM statement may need to be changed.
#For more information, please see https://aka.ms/containercompat

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["Services/OMS.WMS.MasterData.Api/OMS.WMS.MasterData.Api.csproj", "Services/OMS.WMS.MasterData.Api/"]
COPY ["Shared/OMS.WMS.Data/OMS.WMS.Data.csproj", "Shared/OMS.WMS.Data/"]
COPY ["Shared/OMS.WMS.Models/OMS.WMS.Models.csproj", "Shared/OMS.WMS.Models/"]
COPY ["Shared/OMS.WMS.Utilities/OMS.WMS.Utilities.csproj", "Shared/OMS.WMS.Utilities/"]
RUN dotnet restore "Services/OMS.WMS.MasterData.Api/OMS.WMS.MasterData.Api.csproj"
COPY . .
WORKDIR "/src/Services/OMS.WMS.MasterData.Api"
RUN dotnet build "OMS.WMS.MasterData.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OMS.WMS.MasterData.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OMS.WMS.MasterData.Api.dll"]