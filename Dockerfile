FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/ConsoleApp1.csproj ./StudentQualification/
WORKDIR /src/StudentQualification
RUN dotnet restore ConsoleApp1.csproj
COPY src/ ./
RUN dotnet publish ConsoleApp1.csproj --configuration Release --no-restore --output /app/publish

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "ConsoleApp1.dll"]
