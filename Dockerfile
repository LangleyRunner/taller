FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["BestPractices/Best Practices.csproj", "BestPractices/"]
RUN dotnet restore "BestPractices/Best Practices.csproj"
COPY BestPractices/ BestPractices/
RUN dotnet publish "BestPractices/Best Practices.csproj" -c Release --no-restore -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
USER app
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000
ENTRYPOINT ["sh", "-c", "exec dotnet 'Best Practices.dll' --urls http://0.0.0.0:${PORT:-10000}"]
