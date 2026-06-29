FROM mcr.microsoft.com/dotnet/sdk:8.0 AS restore
WORKDIR /src
COPY ["TodoApp.Mvc.csproj", "./"]
RUN dotnet restore "TodoApp.Mvc.csproj"

FROM restore AS build
WORKDIR /src
COPY . .
RUN dotnet build "TodoApp.Mvc.csproj" -c Release -o /app/build
FROM build AS publish
RUN dotnet publish "TodoApp.Mvc.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
RUN addgroup --system appgroup && adduser --system --ingroup appgroup appuser
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
USER appuser
EXPOSE 8080
ENTRYPOINT ["dotnet", "TodoApp.Mvc.dll"]
