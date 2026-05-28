# --- Build stage: restore + publish the ASP.NET Core host ---
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files first so `restore` is cached when only source changes.
COPY ImageSearch.slnx ./
COPY Shared/Shared.csproj Shared/
COPY Download/Download.csproj Download/
COPY Resize/Resize.csproj Resize/
COPY Server/Server.csproj Server/
RUN dotnet restore Server/Server.csproj

COPY . .
RUN dotnet publish Server/Server.csproj -c Release -o /app/publish

# --- Runtime stage ---
FROM mcr.microsoft.com/dotnet/aspnet:10.0
# SkiaSharp's native lib needs fontconfig present on Linux.
RUN apt-get update \
    && apt-get install -y --no-install-recommends libfontconfig1 \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Server.dll"]
