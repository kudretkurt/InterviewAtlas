# Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files first for restore cache
COPY InterviewAtlas.sln ./
COPY src/InterviewAtlas.Domain/InterviewAtlas.Domain.csproj src/InterviewAtlas.Domain/
COPY src/InterviewAtlas.Application/InterviewAtlas.Application.csproj src/InterviewAtlas.Application/
COPY src/InterviewAtlas.Infrastructure/InterviewAtlas.Infrastructure.csproj src/InterviewAtlas.Infrastructure/
COPY src/InterviewAtlas.API/InterviewAtlas.API.csproj src/InterviewAtlas.API/
COPY src/InterviewAtlas.Web/InterviewAtlas.Web.csproj src/InterviewAtlas.Web/

RUN dotnet restore ./InterviewAtlas.sln

# Copy everything and publish
COPY . .
RUN dotnet publish src/InterviewAtlas.API/InterviewAtlas.API.csproj -c Release -o /app/publish /p:UseAppHost=false

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Kestrel listens on 8080 in container
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "InterviewAtlas.API.dll"]
