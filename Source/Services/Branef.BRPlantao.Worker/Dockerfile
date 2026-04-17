# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:6.0-focal AS build
WORKDIR /src
COPY . .

# Restore and Publish
RUN dotnet restore "Branef.BRPlantao.sln"
RUN dotnet publish "./Services/Branef.BRPlantao.Worker/Branef.BRPlantao.Worker.csproj" -c release -o /app /p:UseAppHost=false

# Serve Stage
FROM mcr.microsoft.com/dotnet/aspnet:6.0-focal
WORKDIR /app
COPY --from=build /app ./
ENTRYPOINT ["dotnet", "Branef.BRPlantao.Worker.dll"]

