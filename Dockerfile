FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/AnywareTaskManagement.API/AnywareTaskManagement.API.csproj", "src/AnywareTaskManagement.API/"]
COPY ["src/AnywareTaskManagement.Application/AnywareTaskManagement.Application.csproj", "src/AnywareTaskManagement.Application/"]
COPY ["src/AnywareTaskManagement.Domain/AnywareTaskManagement.Domain.csproj", "src/AnywareTaskManagement.Domain/"]
COPY ["src/AnywareTaskManagement.Infrastructure/AnywareTaskManagement.Infrastructure.csproj", "src/AnywareTaskManagement.Infrastructure/"]

# Restore packages
RUN dotnet restore "src/AnywareTaskManagement.API/AnywareTaskManagement.API.csproj"

# Copy everything else
COPY . .

# Build
WORKDIR "/src/src/AnywareTaskManagement.API"
RUN dotnet build "AnywareTaskManagement.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AnywareTaskManagement.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AnywareTaskManagement.API.dll"]
