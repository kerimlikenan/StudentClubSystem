FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Directory.Build.props ./
COPY StudentClubSystem.Domain/*.csproj StudentClubSystem.Domain/
COPY StudentClubSystem.Application/*.csproj StudentClubSystem.Application/
COPY StudentClubSystem.Infrastructure/*.csproj StudentClubSystem.Infrastructure/
COPY StudentClubSystem/*.csproj StudentClubSystem/
RUN dotnet restore StudentClubSystem/StudentClubSystem.csproj
COPY StudentClubSystem.Domain/ StudentClubSystem.Domain/
COPY StudentClubSystem.Application/ StudentClubSystem.Application/
COPY StudentClubSystem.Infrastructure/ StudentClubSystem.Infrastructure/
COPY StudentClubSystem/ StudentClubSystem/
RUN dotnet publish StudentClubSystem/StudentClubSystem.csproj -c Release --no-restore -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "StudentClubSystem.Api.dll"]
