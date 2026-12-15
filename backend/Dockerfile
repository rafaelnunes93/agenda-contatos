FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props Directory.Packages.props ./
COPY src/Agenda.Domain/Agenda.Domain.csproj src/Agenda.Domain/
COPY src/Agenda.Application/Agenda.Application.csproj src/Agenda.Application/
COPY src/Agenda.Infrastructure/Agenda.Infrastructure.csproj src/Agenda.Infrastructure/
COPY src/Agenda.Api/Agenda.Api.csproj src/Agenda.Api/
RUN dotnet restore src/Agenda.Api/Agenda.Api.csproj

COPY src/ src/
RUN dotnet publish src/Agenda.Api/Agenda.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Agenda.Api.dll"]
