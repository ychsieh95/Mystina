<!-- markdownlint-disable-file MD041 -->
[English](README.md) | [繁體中文](README.zh-TW.md)

# Mystina

Mystina is a fan-made companion website and database for the game **天外Online (Mystina Online)**, built with ASP.NET Core Razor Pages. It provides hero data, equipment information, quest guides, maps, resources, and a community message board.

## Features

- **Heroes** — details, skill cards, passive skill cards, hidden skills, equipment cards, cuisines, and a hero calculator
- **Equipments** — equipment index, special stones, and text fragments
- **Quests** — quest index, Atlantis, professions, rebirth, and star missions
- **Maps** — map index and Atlantis map
- **Resources** — guides and shared resources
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

Copy `Mystina/appsettings.Example.json` to `Mystina/appsettings.Development.json` (or `appsettings.json`) and fill in your own values:

```json
{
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

### Run locally

```bash
cd Mystina
dotnet restore
dotnet run
```

### Run with Docker

`docker-compose.yml` is gitignored since it contains host-specific volume paths, so create your own in the project root:

```yaml
version: '3'
services:
  mystina-docker:
    image: mystina-docker
    container_name: mystina-docker
    ports:
      - 8300:8080
    volumes:
      - /path/to/your/message-board.db:/app/files/database/message-board.db
```

Then build and run:

```bash
docker compose up -d --build
```

This maps the container's port `8080` to host port `8300`, and mounts a persistent database volume for the message board.

## License

- Source code is licensed under the [MIT License](LICENSE.txt).
- Site content, unless otherwise noted, is licensed under [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/).
