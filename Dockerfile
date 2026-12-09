FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src

COPY ["WebApp/WebApp.csproj", "WebApp/"]
COPY ["CrossComponentCommunication/CrossComponentCommunication.csproj", "CrossComponentCommunication/"]
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Helper/Helper.csproj", "Helper/"]
COPY ["Repository/Repository.csproj", "Repository/"]
RUN dotnet restore "WebApp/WebApp.csproj"

COPY . .
WORKDIR /src/WebApp
RUN dotnet publish "WebApp.csproj" -c Release -o /app/publish --no-restore
RUN rm -f /app/publish/appsettings.Production.json

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "WebApp.dll"]
