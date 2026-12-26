FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore src/IsabelCastadere.Web/IsabelCastadere.Web.csproj
RUN dotnet publish src/IsabelCastadere.Web/IsabelCastadere.Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
# Keep media uploaded by the CMS across container restarts and deployments.
VOLUME ["/app/wwwroot/uploads"]
ENTRYPOINT ["dotnet", "IsabelCastadere.Web.dll"]