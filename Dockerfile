FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["UsersAPI.Api/UsersAPI.Api.csproj", "UsersAPI.Api/"]
COPY ["UsersAPI.Application/UsersAPI.Application.csproj", "UsersAPI.Application/"]
COPY ["UsersAPI.Domain/UsersAPI.Domain.csproj", "UsersAPI.Domain/"]
COPY ["UsersAPI.Infrastructure/UsersAPI.Infrastructure.csproj", "UsersAPI.Infrastructure/"]
RUN dotnet restore "UsersAPI.Api/UsersAPI.Api.csproj"
COPY . .
WORKDIR "/src/UsersAPI.Api"
RUN dotnet build "UsersAPI.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "UsersAPI.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "UsersAPI.Api.dll"]
