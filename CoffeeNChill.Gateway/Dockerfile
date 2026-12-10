# Stage 1: build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["CoffeeNChill.Gateway.csproj", "./"]
RUN dotnet restore "CoffeeNChill.Gateway.csproj"
COPY . .
RUN dotnet publish "CoffeeNChill.Gateway.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: runtime (ASP.NET images listen on 8080 by default)
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "CoffeeNChill.Gateway.dll"]
