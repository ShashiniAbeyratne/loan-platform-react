FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/gateway/LoanPlatform.Gateway/LoanPlatform.Gateway.csproj", "src/gateway/LoanPlatform.Gateway/"]
COPY ["src/app-host/LoanPlatform.ServiceDefaults/LoanPlatform.ServiceDefaults.csproj", "src/app-host/LoanPlatform.ServiceDefaults/"]

RUN dotnet restore "src/gateway/LoanPlatform.Gateway/LoanPlatform.Gateway.csproj"

COPY . .
RUN dotnet publish "src/gateway/LoanPlatform.Gateway/LoanPlatform.Gateway.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "LoanPlatform.Gateway.dll"]
