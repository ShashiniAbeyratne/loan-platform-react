FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/services/risk-scoring/RiskScoring.API/RiskScoring.API.csproj", "src/services/risk-scoring/RiskScoring.API/"]
COPY ["src/services/risk-scoring/RiskScoring.Application/RiskScoring.Application.csproj", "src/services/risk-scoring/RiskScoring.Application/"]
COPY ["src/services/risk-scoring/RiskScoring.Infrastructure/RiskScoring.Infrastructure.csproj", "src/services/risk-scoring/RiskScoring.Infrastructure/"]
COPY ["src/services/risk-scoring/RiskScoring.Domain/RiskScoring.Domain.csproj", "src/services/risk-scoring/RiskScoring.Domain/"]
COPY ["src/app-host/LoanPlatform.ServiceDefaults/LoanPlatform.ServiceDefaults.csproj", "src/app-host/LoanPlatform.ServiceDefaults/"]

RUN dotnet restore "src/services/risk-scoring/RiskScoring.API/RiskScoring.API.csproj"

COPY . .
RUN dotnet publish "src/services/risk-scoring/RiskScoring.API/RiskScoring.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "RiskScoring.API.dll"]
