FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
ENV DOTNET_NOLOGO=true \
    NUGET_XMLDOC_MODE=skip
WORKDIR /src

# Copy csproj files to leverage layer caching for restore
COPY ["src/ProductApi.Api/ProductApi.Api.csproj", "src/ProductApi.Api/"]
COPY ["src/ProductApi.Application/ProductApi.Application.csproj", "src/ProductApi.Application/"]
COPY ["src/ProductApi.Contracts/ProductApi.Contracts.csproj", "src/ProductApi.Contracts/"]
COPY ["src/ProductApi.Infrastructure/ProductApi.Infrastructure.csproj", "src/ProductApi.Infrastructure/"]
COPY ["src/ProductApi.Persistence/ProductApi.Persistence.csproj", "src/ProductApi.Persistence/"]
COPY ["src/ProductApi.SharedKernel/ProductApi.SharedKernel.csproj", "src/ProductApi.SharedKernel/"]
COPY ["src/WebApplication1.Domain/WebApplication1.Domain.csproj", "src/WebApplication1.Domain/"]

RUN dotnet restore "src/ProductApi.Api/ProductApi.Api.csproj"

# Copy the rest of the source and build
COPY . .
WORKDIR /src/src/ProductApi.Api
RUN dotnet build "ProductApi.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR /src/src/ProductApi.Api
RUN dotnet publish "ProductApi.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProductApi.Api.dll"]
