<!-- markdownlint-disable-file MD041 -->
[English](README.md) | [繁體中文](README.zh-TW.md)

# Mystina

Mystina is a fan-made companion website and database for the game **天外Online (Mystina Online)**, built with ASP.NET Core Razor Pages. It provides hero data, equipment information, quest guides, maps, resources, and a community message board.

## Features

- **Heroes** — details, skill cards, passive skill cards, hidden skills, equipment cards, runes, cuisines, and a hero calculator
- **Equipments** — equipment index, special stones, and text fragments
- **Quests** — quest index, Atlantis, professions, rebirth, and star missions
- **Maps** — map index and Atlantis map
- **Resources** — potion tables, role and equipment images, and a Windows 10 lag fix guide
- **Message Board** — community messages with hCaptcha protection and Telegram notifications

## Tech Stack

- ASP.NET Core 10.0 (Razor Pages)
- Dapper + SQLite
- Telegram.Bot
- hCaptcha

## Getting Started

### Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Configuration

Copy `appsettings.Example.json` to `appsettings.json` and fill in your own values:

```json
{
  "ConnectionStrings": {
    "MystinaConnection": "Data Source=./files/database/mystina.db;",
    "MessageBoardConnection": "Data Source=./files/database/message-board.db;"
  },
  "hCaptcha": {
    "SiteKey": "your-hcaptcha-site-key",
    "Secret": "your-hcaptcha-secret"
  },
  "TelegramNotify": {
    "BotToken": "your-telegram-bot-token",
    "ChannelId": "your-telegram-channel-id"
  }
}
```

The two connection strings serve different purposes:

- `MystinaConnection` — the read-only content database shipped with the repository at `files/database/mystina.db`.
- `MessageBoardConnection` — the writable message-board database. Point it at a local file while developing so you never write to the production message board.

`appsettings.json` is gitignored, so your local values stay on your machine. Any setting can also be overridden with an environment variable using the `__` separator — for example `ConnectionStrings__MessageBoardConnection`, which is how the Docker setup below points the message board at its mounted database.

### Run locally

```bash
dotnet restore
dotnet run
```

The site is then served at <http://localhost:5000>.

On startup, Mystina creates the parent directory, SQLite file, and `Messages` table when the configured message-board database does not exist. The read-only content database at `files/database/mystina.db` remains part of the repository.

### Run with Docker

Create the runtime configuration:

```bash
cp appsettings.Example.json appsettings.json
```

Edit `appsettings.json` and review the host database path in `Docker/compose.yaml` for your environment. `appsettings.json` is gitignored so local settings and secrets are not committed, and `.dockerignore` keeps it out of the image. Compose mounts `appsettings.json` read-only at `/app/appsettings.json` and a writable host database directory at `/data`. The connection-string environment variable points the message board to `/data/message-board.db`.

Then build and run:

```bash
docker compose -f Docker/compose.yaml up -d --build
```

This publishes the container's port `8080` on host port `8080`; change the `ports` mapping in `Docker/compose.yaml` to use a different host port. The container runs as the .NET image's non-root `$APP_UID`; ensure that user can write to the host database directory.

## License

- Source code is licensed under the [MIT License](LICENSE.txt).
- Site content, unless otherwise noted, is licensed under [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/).
