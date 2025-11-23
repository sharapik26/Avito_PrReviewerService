FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src

COPY PrReviewerSystem.Domain/PrReviewerSystem.Domain.csproj PrReviewerSystem.Domain/
COPY PrReviewerSystem.Application/PrReviewerSystem.Application.csproj PrReviewerSystem.Application/
COPY PrReviewerSystem.Infrastructure/PrReviewerSystem.Infrastructure.csproj PrReviewerSystem.Infrastructure/
COPY PrReviewerSystem.Api/PrReviewerSystem.Api.csproj PrReviewerSystem.Api/

RUN dotnet restore PrReviewerSystem.Api/PrReviewerSystem.Api.csproj

COPY . .

WORKDIR /src/PrReviewerSystem.Api
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:7.0
WORKDIR /app
COPY --from=build /app ./

EXPOSE 80
ENTRYPOINT ["dotnet", "PrReviewerSystem.Api.dll"]
