FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

COPY EscapeRoom.sln ./
COPY Game.API/Game.API.csproj Game.API/
COPY Game.Core/Game.Core.csproj Game.Core/

RUN dotnet restore EscapeRoom.sln

COPY . .

WORKDIR /src/Game.API
RUN dotnet publish -c Release -o /app/out

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/out .
EXPOSE 80
ENV ASPNETCORE_URLS=http://+:80
#ENV ASPNETCORE_ENVIRONMENT=Lan
ENTRYPOINT ["dotnet", "Game.API.dll"]

