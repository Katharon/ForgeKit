FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY global.json Directory.Build.props Directory.Packages.props NuGet.config ./
COPY src/backend/Project.slnx ./src/backend/Project.slnx
COPY src/backend/Project.Domain/Project.Domain.csproj ./src/backend/Project.Domain/
COPY src/backend/Project.Application/Project.Application.csproj ./src/backend/Project.Application/
COPY src/backend/Project.Infrastructure/Project.Infrastructure.csproj ./src/backend/Project.Infrastructure/
COPY src/backend/Project.Composition/Project.Composition.csproj ./src/backend/Project.Composition/
COPY src/backend/Project.Api/Project.Api.csproj ./src/backend/Project.Api/
COPY src/backend/Project.Worker/Project.Worker.csproj ./src/backend/Project.Worker/
COPY src/backend/Project.AppHost/Project.AppHost.csproj ./src/backend/Project.AppHost/
RUN dotnet restore src/backend/Project.Api/Project.Api.csproj
COPY src/backend ./src/backend
RUN dotnet publish src/backend/Project.Api/Project.Api.csproj -c Release -o /app/publish --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Project.Api.dll"]
