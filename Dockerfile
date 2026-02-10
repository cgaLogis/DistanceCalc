FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY src/DistanceCalc.Domain/DistanceCalc.Domain.csproj ./src/DistanceCalc.Domain/
COPY src/DistanceCalc.Application/DistanceCalc.Application.csproj ./src/DistanceCalc.Application/
COPY src/DistanceCalc.Infrastructure/DistanceCalc.Infrastructure.csproj ./src/DistanceCalc.Infrastructure/
COPY src/DistanceCalc.Api/DistanceCalc.Api.csproj ./src/DistanceCalc.Api/
RUN dotnet restore ./src/DistanceCalc.Api/DistanceCalc.Api.csproj

COPY . ./
RUN dotnet publish ./src/DistanceCalc.Api -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 5432
COPY --from=build /app/out .
ENTRYPOINT ["dotnet", "DistanceCalc.Api.dll"]
