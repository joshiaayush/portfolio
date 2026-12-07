# Build stage: compile and publish the app
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY AayushPortfolio.csproj ./
RUN dotnet restore
COPY . ./
RUN dotnet publish AayushPortfolio.csproj -c Release -o /app/publish

# Run stage: small runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
ENV ASPNETCORE_ENVIRONMENT=Production
ENV PORT=10000
EXPOSE 10000
ENTRYPOINT ["dotnet", "AayushPortfolio.dll"]
