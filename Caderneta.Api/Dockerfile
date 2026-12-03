FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Caderneta.Api/Caderneta.Api.csproj", "Caderneta.Api/"]
RUN dotnet restore "Caderneta.Api/Caderneta.Api.csproj"

COPY . .
WORKDIR /src/Caderneta.Api
RUN dotnet publish "Caderneta.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Caderneta.Api.dll"]
