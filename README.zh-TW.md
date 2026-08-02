<!-- markdownlint-disable-file MD041 -->
[English](README.md) | [繁體中文](README.zh-TW.md)

# Mystina

Mystina 是為遊戲 **天外Online（Mystina Online）** 打造的同人攻略資料網站，使用 ASP.NET Core Razor Pages 開發。網站提供角色資料、裝備資訊、任務攻略、地圖、資源整理，以及社群留言板。

## 功能

- **角色** — 角色詳情、技能卡、被動技能卡、隱藏技能、裝備卡、料理，以及角色計算機
- **裝備** — 裝備列表、特殊寶石，以及文字碎片
- **任務** — 任務列表、亞特蘭提斯、轉職，轉生，以及星任務
- **地圖** — 地圖列表，以及亞特蘭提斯地圖
- **資源** — 各類攻略與共用資源
- **留言板** — 社群留言功能，具備 hCaptcha 驗證與 Telegram 通知

## 技術棧

- ASP.NET Core 10.0（Razor Pages）
- Dapper + SQLite
- Telegram.Bot
- hCaptcha

## 開始使用

### 先決條件

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### 設定

複製 `Mystina/appsettings.Example.json` 為 `Mystina/appsettings.Development.json`（或 `appsettings.json`），並填入自己的設定值：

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

### 本機執行

```bash
cd Mystina
dotnet restore
dotnet run
```

### 使用 Docker 執行

`docker-compose.yml` 已加入 `.gitignore`，因為其中包含主機專屬的磁碟區路徑，請自行在專案根目錄建立：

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

接著建置並執行：

```bash
docker compose up -d --build
```

此設定會將容器的 `8080` 埠對應至主機的 `8300` 埠，並掛載持久化資料庫磁碟區供留言板使用。

## 授權

- 原始碼採用 [MIT License](LICENSE.txt) 授權。
- 網站內容除另有標示外，皆採用 [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/) 授權。
