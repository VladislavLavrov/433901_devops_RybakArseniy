FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/MetalEnergy.Web/MetalEnergy.Web.csproj", "src/MetalEnergy.Web/"]
RUN dotnet restore "src/MetalEnergy.Web/MetalEnergy.Web.csproj"
COPY . .
WORKDIR /src/src/MetalEnergy.Web
RUN dotnet publish "MetalEnergy.Web.csproj" --configuration Release --output /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "MetalEnergy.Web.dll"]
