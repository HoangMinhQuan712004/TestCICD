FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution và csproj để restore dependencies (caching layer)
COPY Misa.Web.API.sln ./
COPY Misa.Web.API/Misa.Web.API.csproj Misa.Web.API/
COPY MISA.Web06.BL/MISA.Web06.BL.csproj MISA.Web06.BL/
COPY MISA.Web06.Common/MISA.Web06.Common.csproj MISA.Web06.Common/
COPY MISA.Web06.DL/MISA.Web06.DL.csproj MISA.Web06.DL/

RUN dotnet restore

# Copy toàn bộ code và build
COPY . .
RUN dotnet publish Misa.Web.API/Misa.Web.API.csproj -c Release -o /app/publish

# Môi trường chạy
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Cấu hình port và môi trường chạy
EXPOSE 5016
ENV ASPNETCORE_URLS=http://+:5016
ENV ASPNETCORE_ENVIRONMENT=Development

ENTRYPOINT ["dotnet", "Misa.Web.API.dll"]
