# Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY InterviewAtlas.sln ./
COPY src/InterviewAtlas.Domain/InterviewAtlas.Domain.csproj src/InterviewAtlas.Domain/
COPY src/InterviewAtlas.Application/InterviewAtlas.Application.csproj src/InterviewAtlas.Application/
COPY src/InterviewAtlas.Web/InterviewAtlas.Web.csproj src/InterviewAtlas.Web/

RUN dotnet restore ./InterviewAtlas.sln

COPY . .
RUN dotnet publish src/InterviewAtlas.Web/InterviewAtlas.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "InterviewAtlas.Web.dll"]
