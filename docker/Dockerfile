# =========================================================
# Etapa 1: compilar el proyecto
# =========================================================
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiamos primero solo el .csproj para aprovechar el cache de capas de Docker
# (si no cambian las dependencias, "dotnet restore" no se vuelve a ejecutar)
COPY *.csproj ./
RUN dotnet restore

# Ahora sí copiamos el resto del código y publicamos
COPY . .
RUN dotnet publish -c Release -o /app/publish --no-restore

# =========================================================
# Etapa 2: imagen final, liviana, solo con el runtime
# =========================================================
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "LoginApp.dll"]
