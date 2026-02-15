FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["TrueCode.CurrencyService.Api/TrueCode.CurrencyService.Api.csproj", "TrueCode.CurrencyService.Api/"]
RUN dotnet restore "TrueCode.CurrencyService.Api/TrueCode.CurrencyService.Api.csproj"
COPY . .
WORKDIR "/src/TrueCode.CurrencyService.Api"
RUN dotnet build "TrueCode.CurrencyService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "TrueCode.CurrencyService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TrueCode.CurrencyService.Api.dll"]

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]

COPY ["TrueCode.CurrencyService.Api/TrueCode.CurrencyService.Api.csproj", "TrueCode.CurrencyService.Api/"]
COPY ["TrueCode.CurrencyService.Application/TrueCode.CurrencyService.Application.csproj", "TrueCode.CurrencyService.Application/"]
COPY ["TrueCode.CurrencyService.Domain/TrueCode.CurrencyService.Domain.csproj", "TrueCode.CurrencyService.Domain/"]
COPY ["TrueCode.CurrencyService.Infrastructure/TrueCode.CurrencyService.Infrastructure.csproj", "TrueCode.CurrencyService.Infrastructure/"]

RUN dotnet restore "TrueCode.CurrencyService.Api/TrueCode.CurrencyService.Api.csproj"

COPY . .

WORKDIR "/src/TrueCode.CurrencyService.Api"
RUN dotnet build "TrueCode.CurrencyService.Api.csproj" -c Release -o /app/build

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/build .

ENTRYPOINT ["dotnet", "TrueCode.CurrencyService.Api.dll", "--migrate"]