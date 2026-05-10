# Kafka Producer/Consumer — .NET Core Sample

> A minimal, end-to-end **Apache Kafka** sample built on **.NET Core 3.1** using **Confluent.Kafka**: an ASP.NET Core Web API producer, a console consumer, and an MVC web UI that drives the producer over HTTP.

[![.NET](https://img.shields.io/badge/.NET-Core%203.1-512BD4.svg)](https://dotnet.microsoft.com/)
[![Confluent.Kafka](https://img.shields.io/badge/Confluent.Kafka-1.5.3-231F20.svg)](https://github.com/confluentinc/confluent-kafka-dotnet)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](#license)

---

## Why this exists

A compact, runnable reference for the most common Kafka pattern in a .NET shop: **HTTP request → topic → consumer**. Useful as a starting template for event-driven services without dragging in a heavier framework.

## What's included

```
Kafka-Client.sln
├── Kafka-Producer/        # ASP.NET Core Web API — POSTs become Kafka messages
├── Kafka-Consumer/        # Console app — subscribes and prints messages
└── Kafka-Producer-UI/     # ASP.NET Core MVC — form UI that calls the producer API
```

| Project | Type | Role |
|---|---|---|
| `Kafka-Producer` | ASP.NET Core Web API (3.1) | `POST /api/Producer/send` → publishes a `Users` payload to a topic |
| `Kafka-Consumer` | Console app (.NET Core 3.1) | Subscribes to a topic and prints incoming messages |
| `Kafka-Producer-UI` | ASP.NET Core MVC + EF Core | User-facing form; persists users to DB and forwards to the producer API |

## Architecture

```
  Browser
     │  (HTML form)
     ▼
 ┌───────────────────┐    HTTP     ┌──────────────────────┐    Kafka     ┌─────────────────┐
 │ Kafka-Producer-UI │ ──────────▶ │ Kafka-Producer       │ ───────────▶ │ Kafka broker    │
 │ (ASP.NET MVC +    │             │ (ASP.NET Web API)    │   produce    │ (topic: users)  │
 │  EF Core)         │             │  Confluent.Kafka     │              └────────┬────────┘
 └───────────────────┘             └──────────────────────┘                       │ subscribe
                                                                                  ▼
                                                                          ┌────────────────┐
                                                                          │ Kafka-Consumer │
                                                                          │ (console app)  │
                                                                          └────────────────┘
```

## Quickstart

### Prerequisites
- [.NET Core 3.1 SDK](https://dotnet.microsoft.com/download/dotnet/3.1)
- A running Kafka broker (e.g. via Docker — see snippet below)
- (Optional, for the UI) SQL Server / LocalDB for EF Core migrations

### Spin up Kafka locally with Docker
```yaml
# docker-compose.yml
version: "3"
services:
  zookeeper:
    image: confluentinc/cp-zookeeper:7.5.0
    environment:
      ZOOKEEPER_CLIENT_PORT: 2181
  kafka:
    image: confluentinc/cp-kafka:7.5.0
    depends_on: [zookeeper]
    ports: ["9092:9092"]
    environment:
      KAFKA_BROKER_ID: 1
      KAFKA_ZOOKEEPER_CONNECT: zookeeper:2181
      KAFKA_ADVERTISED_LISTENERS: PLAINTEXT://localhost:9092
      KAFKA_OFFSETS_TOPIC_REPLICATION_FACTOR: 1
```
```powershell
docker compose up -d
```

### Configure & run
```powershell
git clone https://github.com/ajay-fitbit/Kafka-Producer.git
cd Kafka-Producer

# 1) Producer API
dotnet run --project Kafka-Producer

# 2) Consumer (in another terminal)
dotnet run --project Kafka-Consumer

# 3) UI (in a third terminal)
dotnet run --project Kafka-Producer-UI
```

Producer endpoint:
```
POST http://localhost:5000/api/Producer/send?topic=users
Content-Type: application/json

{ "Id": 1, "Name": "Ajay", "Email": "test@example.com" }
```

Then watch the consumer terminal print the message.

## Configuration

Both the producer and consumer read Kafka settings from `appsettings.json`. Update `BootstrapServers` to point at your broker (defaults to `localhost:9092` for the docker-compose snippet above).

## Things to know

- Built on **.NET Core 3.1** — long out of mainstream support. For new work, target **.NET 8** and update `Confluent.Kafka` to a current major.
- `Newtonsoft.Json 12.0.3` is used (predates `System.Text.Json` becoming the default) — fine for the sample, swap for new projects.
- The UI project includes EF Core migrations against a local SQL/LocalDB — adjust the connection string in its `appsettings.json` before first run.

## Roadmap

- [ ] Upgrade to .NET 8 + current `Confluent.Kafka`
- [ ] Add Avro / Schema Registry sample
- [ ] Add a `docker-compose.yml` to the repo
- [ ] Replace `Newtonsoft.Json` with `System.Text.Json`
- [ ] Health checks + structured logging

## Related projects

- [`MCP`](https://github.com/ajay-fitbit/MCP) — Python MCP server for SQL Server
- [`AI-Resume-Filter`](https://github.com/ajay-fitbit/AI-Resume-Filter) — multi-agent resume screening
- [`CLR-Project`](https://github.com/ajay-fitbit/CLR-Project) — SQL Server CLR helpers

## Tech stack

`C#` · `.NET Core 3.1` · `ASP.NET Core Web API & MVC` · `Confluent.Kafka 1.5.3` · `Newtonsoft.Json` · `Entity Framework Core`

## Author

**Ajay Singh** — Solutions Architect · agentic AI · MCP · LLM applications
[Portfolio](https://www.itshitechs.com/portfolio/) · [LinkedIn](https://www.linkedin.com/in/ajay-singh-ab40082/) · [GitHub](https://github.com/ajay-fitbit)

## License

MIT
