# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS sdk
WORKDIR ./app
COPY [ "InstanceOrchestrator.csproj", "./" ]
RUN --mount=type=bind,source=NuGet.config,target=/app/NuGet.config dotnet restore
COPY . .
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime
WORKDIR /app
COPY --from=sdk /app/out .
ENV EXEC_PATH=/app/room_server_linux/run.sh
ENV NATS_URL=nats://nats:4222
ENV WORK_DIR=/app/room_server_linux
ENTRYPOINT [ "dotnet", "InstanceOrchestrator.dll" ]