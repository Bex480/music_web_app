FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY *.sln ./
COPY MusicWebApp.API/*.csproj ./MusicWebApp.API/
COPY MusicWebApp.Services/*.csproj ./MusicWebApp.Services/
COPY MusicWebApp.Database/*.csproj ./MusicWebApp.Database/
RUN dotnet restore

COPY . .
WORKDIR /src/MusicWebApp.API
RUN dotnet publish -c Release -o /app

FROM base AS final
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "MusicWebApp.API.dll"]
