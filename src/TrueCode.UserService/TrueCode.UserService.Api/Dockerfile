FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["TrueCode.UserService.Api/TrueCode.UserService.Api.csproj", "TrueCode.UserService.Api/"]
RUN dotnet restore "TrueCode.UserService.Api/TrueCode.UserService.Api.csproj"
COPY . .
WORKDIR "/src/TrueCode.UserService.Api"
RUN dotnet build "TrueCode.UserService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "TrueCode.UserService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TrueCode.UserService.Api.dll"]

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]

COPY ["TrueCode.UserService.Api/TrueCode.UserService.Api.csproj", "TrueCode.UserService.Api/"]
COPY ["TrueCode.UserService.Application/TrueCode.UserService.Application.csproj", "TrueCode.UserService.Application/"]
COPY ["TrueCode.UserService.Domain/TrueCode.UserService.Domain.csproj", "TrueCode.UserService.Domain/"]
COPY ["TrueCode.UserService.Infrastructure/TrueCode.UserService.Infrastructure.csproj", "TrueCode.UserService.Infrastructure/"]

RUN dotnet restore "TrueCode.UserService.Api/TrueCode.UserService.Api.csproj"

COPY . .

WORKDIR "/src/TrueCode.UserService.Api"
RUN dotnet build "TrueCode.UserService.Api.csproj" -c Release -o /app/build

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/build .

ENTRYPOINT ["dotnet", "TrueCode.UserService.Api.dll", "--migrate"]