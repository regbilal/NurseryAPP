FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY src/Nursery.Api/Nursery.Api.csproj ./Nursery.Api/
RUN dotnet restore ./Nursery.Api/Nursery.Api.csproj
COPY src/Nursery.Api/ ./Nursery.Api/
RUN dotnet publish ./Nursery.Api/Nursery.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Nursery.Api.dll"]