FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["UserTasks.GraphQL/UserTasks.GraphQL.csproj", "UserTasks.GraphQL/"]
RUN dotnet restore "UserTasks.GraphQL/UserTasks.GraphQL.csproj"
COPY . .
WORKDIR "/src/UserTasks.GraphQL"
RUN dotnet build "./UserTasks.GraphQL.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./UserTasks.GraphQL.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
USER root
RUN update-ca-certificates
ENTRYPOINT ["dotnet", "UserTasks.GraphQL.dll"]
