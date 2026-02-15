FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project file for layer caching
COPY src/FifteenPuzzle/FifteenPuzzle.csproj src/FifteenPuzzle/
RUN dotnet restore src/FifteenPuzzle

# Copy source and publish
COPY src/ src/
RUN dotnet publish src/FifteenPuzzle -c Release -o /app

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "FifteenPuzzle.dll"]
