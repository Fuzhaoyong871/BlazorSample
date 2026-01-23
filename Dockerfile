# 阶段1：构建应用
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["BlazorSample.csproj", "."]
RUN dotnet restore "BlazorSample.csproj"
COPY . .
RUN dotnet build "BlazorSample.csproj" -c Release -o /app/build

# 阶段2：发布应用
FROM build AS publish
RUN dotnet publish "BlazorSample.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 阶段3：运行应用
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "BlazorSample.dll"]