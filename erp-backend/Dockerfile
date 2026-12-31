FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG CSPROJ
WORKDIR /app
COPY src/ src/
RUN dotnet publish $CSPROJ -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
ARG DLL
WORKDIR /app
COPY --from=build /out .
ENV DLL=$DLL
ENTRYPOINT ["sh", "-c", "exec dotnet $DLL"]
