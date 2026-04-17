# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:6.0-focal AS build
WORKDIR /src
COPY . .

# Restore and Publish
RUN dotnet restore "Branef.BRPlantao.sln"
RUN dotnet publish "./Services/Branef.BRPlantao.API/Branef.BRPlantao.API.csproj" -c release -o /app

# Serve Stage
FROM mcr.microsoft.com/dotnet/aspnet:6.0-focal
WORKDIR /app
COPY --from=build /app ./

# Expor a porta 80 para o Docker
EXPOSE 80

ENTRYPOINT ["dotnet", "Branef.BRPlantao.API.dll"]
