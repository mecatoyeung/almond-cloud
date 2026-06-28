# Stage 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy the project file and restore dependencies
# Note: This assumes your project file is named 'backend.csproj'.
# If it has a different name, you'll need to update it here and in the lines below.
COPY ["backend.csproj", "."]
RUN dotnet restore "./backend.csproj"

# Copy the rest of the source code
COPY . .
WORKDIR "/src/."

# Build the application in Release configuration
RUN dotnet build "backend.csproj" -c Release -o /app/build

# Stage 2: Publish the application
FROM build AS publish
RUN dotnet publish "backend.csproj" -c Release -o /app/publish

# Stage 3: Create the final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
RUN mkdir -p /https
COPY --from=publish /app/publish .

# Set the entry point for the container
ENTRYPOINT ["dotnet", "backend.dll"]