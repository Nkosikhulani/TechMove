# Stage 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore dependencies
COPY ["MyProject.csproj", "./"]
RUN dotnet restore "MyProject.csproj"

# Build the app
COPY . .
RUN dotnet build "MyProject.csproj" -c Release -o /app/build

# Stage 2: Publish the application
FROM build AS publish
RUN dotnet publish "MyProject.csproj" -c Release -o /app/publish

# Stage 3: Create the final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
COPY --from=publish /app/publish .

# Tell the container which DLL to run
ENTRYPOINT ["dotnet", "MyProject.dll"]