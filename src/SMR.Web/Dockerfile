# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files first and restore, so dependency restore is cached
# independently of source code changes.
COPY ["src/SMR.Domain/SMR.Domain.csproj", "src/SMR.Domain/"]
COPY ["src/SMR.Application/SMR.Application.csproj", "src/SMR.Application/"]
COPY ["src/SMR.Infrastructure/SMR.Infrastructure.csproj", "src/SMR.Infrastructure/"]
COPY ["src/SMR.Web/SMR.Web.csproj", "src/SMR.Web/"]
RUN dotnet restore "src/SMR.Web/SMR.Web.csproj"

COPY . .
WORKDIR /src/src/SMR.Web
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SMR.Web.dll"]
