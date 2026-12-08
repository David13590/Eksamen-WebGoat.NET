# https://hub.docker.com/_/microsoft-dotnet
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR ./sources

# copy everything else and build app
COPY WebGoat.NET/. ./sources/WebGoat.NET/
WORKDIR ./sources/WebGoat.NET
RUN dotnet publish -c release -o /app 

# final stage/image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app ./
COPY WebGoat.NET/. /src/WebGoat.NET/

LABEL org.opencontainers.image.source=https://github.com/tobyash86/WebGoat.NET
LABEL org.opencontainers.image.description="WebGoat.NET - port of original WebGoat.NET (.NET Framework) to .NET"


ARG TARGETARCH
RUN apt-get update \
	&& apt-get install -y --no-install-recommends ca-certificates curl \
	&& case "$TARGETARCH" in \
		amd64) snyk_binary=snyk-linux ;; \
		arm64) snyk_binary=snyk-linux-arm64 ;; \
		*) echo "Unsupported architecture: $TARGETARCH" >&2; exit 1 ;; \
	esac \
	&& curl --fail --silent --show-error --location --compressed "https://downloads.snyk.io/cli/stable/${snyk_binary}" -o /usr/local/bin/snyk \
	&& chmod +x /usr/local/bin/snyk \
	&& rm -rf /var/lib/apt/lists/*

ENTRYPOINT ["dotnet", "WebGoat.NET.dll"] 
