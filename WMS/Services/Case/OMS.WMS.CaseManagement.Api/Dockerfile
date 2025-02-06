#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

#Depending on the operating system of the host machines(s) that will build or run the containers, the image specified in the FROM statement may need to be changed.
#For more information, please see https://aka.ms/containercompat

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
RUN apt-get update
#RUN apt-get -qy install --no-install-recommends wget
#RUN wget https://github.com/wkhtmltopdf/packaging/releases/download/0.12.6.1-2/wkhtmltox_0.12.6.1-2.bullseye_amd64.deb
COPY ["WMS/Services/Case/OMS.WMS.CaseManagement.Api/wwwroot/Rotativa/wkhtmltox_0.12.6.1-2.bullseye_amd64.deb", "./wkhtmltox_0.12.6.1-2.bullseye_amd64.deb"]
RUN apt  -y install ./wkhtmltox_0.12.6.1-2.bullseye_amd64.deb 
RUN mkdir -p /app/wwwroot/Rotativa/
RUN cp -r /usr/local/bin/wkhtmltoimage /app/wwwroot/Rotativa/wkhtmltoimage
RUN cp -r /usr/local/bin/wkhtmltopdf /app/wwwroot/Rotativa/wkhtmltopdf

WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["WMS/Services/Case/OMS.WMS.CaseManagement.Api/OMS.WMS.CaseManagement.Api.csproj", "WMS/Services/Case/OMS.WMS.CaseManagement.Api/"]
COPY ["WMS/Services/Case/OMS.WMS.CaseManagement.Service/OMS.WMS.CaseManagement.Service.csproj", "WMS/Services/Case/OMS.WMS.CaseManagement.Service/"]
COPY ["BuildingBlocks/BuildingBlocks.Infrastructure/BuildingBlocks.Infrastructure.csproj", "BuildingBlocks/BuildingBlocks.Infrastructure/"]
COPY ["BuildingBlocks/BuildingBlocks.Domain/BuildingBlocks.Domain.csproj", "BuildingBlocks/BuildingBlocks.Domain/"]
RUN dotnet restore "WMS/Services/Case/OMS.WMS.CaseManagement.Api/OMS.WMS.CaseManagement.Api.csproj"
COPY . .
WORKDIR "/src/WMS/Services/Case/OMS.WMS.CaseManagement.Api"
RUN dotnet build "OMS.WMS.CaseManagement.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OMS.WMS.CaseManagement.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OMS.WMS.CaseManagement.Api.dll"]