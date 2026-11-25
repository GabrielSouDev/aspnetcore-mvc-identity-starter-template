FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS base
RUN apk add --no-cache krb5-libs
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["StarterTemplate.Web/StarterTemplate.Web.csproj", "StarterTemplate.Web/"]
RUN dotnet restore "./StarterTemplate.Web/StarterTemplate.Web.csproj"
COPY . .
RUN rm -f StarterTemplate.Web/appsettings*.json
WORKDIR "/src/StarterTemplate.Web"
RUN dotnet build "./StarterTemplate.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./StarterTemplate.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "StarterTemplate.Web.dll"]