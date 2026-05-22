FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY common.props ./
COPY global.json ./
COPY src/SjcEBooking.Application/SjcEBooking.Application.csproj src/SjcEBooking.Application/
COPY src/SjcEBooking.DomainService/SjcEBooking.DomainService.csproj src/SjcEBooking.DomainService/
COPY src/SjcEBooking.DomainService.Share/SjcEBooking.DomainService.Share.csproj src/SjcEBooking.DomainService.Share/
COPY src/SjcEBooking.SqlServer/SjcEBooking.SqlServer.csproj src/SjcEBooking.SqlServer/
COPY src/SjcEBooking.Web.Core/SjcEBooking.Web.Core.csproj src/SjcEBooking.Web.Core/
COPY src/SjcEBooking.Web.Host/SjcEBooking.Web.Host.csproj src/SjcEBooking.Web.Host/

RUN dotnet restore src/SjcEBooking.Web.Host/SjcEBooking.Web.Host.csproj

COPY . .
RUN dotnet publish src/SjcEBooking.Web.Host/SjcEBooking.Web.Host.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/playwright/dotnet:v1.55.0-noble AS runtime
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production
ENV PLAYWRIGHT_BROWSERS_PATH=/ms-playwright


# 安装 fontconfig
RUN apt-get update && apt-get install -y \
    fontconfig \
    && rm -rf /var/lib/apt/lists/*

# 创建字体目录
RUN mkdir -p /usr/share/fonts/truetype/custom

# 复制字体
COPY src/fonts/lucon.ttf /usr/share/fonts/truetype/custom/

# 刷新字体缓存
RUN fc-cache -f -v


COPY --from=build /app/publish ./

EXPOSE 21021

ENTRYPOINT ["dotnet", "SjcEBooking.Web.Host.dll"]
