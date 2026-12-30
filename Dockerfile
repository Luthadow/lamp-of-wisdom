FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS build
WORKDIR /src
COPY ["backend/LampOfWisdom.Backend.csproj", "backend/"]
RUN dotnet restore "backend/LampOfWisdom.Backend.csproj"
COPY backend/ backend/
WORKDIR /src/backend
RUN dotnet build "LampOfWisdom.Backend.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "LampOfWisdom.Backend.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LampOfWisdom.Backend.dll"]
