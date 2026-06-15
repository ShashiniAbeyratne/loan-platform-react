FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/services/loan-application/LoanApplication.API/LoanApplication.API.csproj", "src/services/loan-application/LoanApplication.API/"]
COPY ["src/services/loan-application/LoanApplication.Application/LoanApplication.Application.csproj", "src/services/loan-application/LoanApplication.Application/"]
COPY ["src/services/loan-application/LoanApplication.Infrastructure/LoanApplication.Infrastructure.csproj", "src/services/loan-application/LoanApplication.Infrastructure/"]
COPY ["src/services/loan-application/LoanApplication.Domain/LoanApplication.Domain.csproj", "src/services/loan-application/LoanApplication.Domain/"]
COPY ["src/app-host/LoanPlatform.ServiceDefaults/LoanPlatform.ServiceDefaults.csproj", "src/app-host/LoanPlatform.ServiceDefaults/"]

RUN dotnet restore "src/services/loan-application/LoanApplication.API/LoanApplication.API.csproj"

COPY . .
RUN dotnet publish "src/services/loan-application/LoanApplication.API/LoanApplication.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "LoanApplication.API.dll"]
