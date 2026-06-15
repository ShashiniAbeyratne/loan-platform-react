FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/services/notifications/Notifications.Service/Notifications.Service.csproj", "src/services/notifications/Notifications.Service/"]
COPY ["src/app-host/LoanPlatform.ServiceDefaults/LoanPlatform.ServiceDefaults.csproj", "src/app-host/LoanPlatform.ServiceDefaults/"]

RUN dotnet restore "src/services/notifications/Notifications.Service/Notifications.Service.csproj"

COPY . .
RUN dotnet publish "src/services/notifications/Notifications.Service/Notifications.Service.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Notifications.Service.dll"]
