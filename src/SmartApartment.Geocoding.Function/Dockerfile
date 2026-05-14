FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build

WORKDIR /src

COPY . .

RUN dotnet restore SmartApartment.Geocoding.Function.csproj

RUN dotnet publish SmartApartment.Geocoding.Function.csproj \
    -c Release \
    -r linux-x64 \
    --self-contained true \
    -p:PublishSingleFile=true \
    -p:PublishTrimmed=false \
    -o /app/publish

FROM mcr.microsoft.com/dotnet/runtime-deps:7.0

WORKDIR /var/task

COPY --from=build /app/publish/ .

RUN chmod +x /var/task/SmartApartment.Geocoding.Function

ENTRYPOINT ["/var/task/SmartApartment.Geocoding.Function"]