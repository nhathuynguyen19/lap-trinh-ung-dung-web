#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["QuanLyNhanSu.Web/QuanLyNhanSu.Web.csproj", "QuanLyNhanSu.Web/"]
RUN dotnet restore "./QuanLyNhanSu.Web/./QuanLyNhanSu.Web.csproj"
COPY . .
WORKDIR "/src/QuanLyNhanSu.Web"
RUN dotnet build "./QuanLyNhanSu.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./QuanLyNhanSu.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "QuanLyNhanSu.Web.dll"]