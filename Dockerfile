FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/services/loan-application/LoanApplication.API/LoanApplication.API.csproj", "src/services/loan-application/LoanApplication.API/"]
RUN dotnet restore "src/services/loan-application/LoanApplication.API/LoanApplication.API.csproj"
COPY . .
RUN dotnet publish "src/services/loan-application/LoanApplication.API/LoanApplication.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "LoanApplication.API.dll"]
