<!-- markdownlint-disable-file MD041 -->
[English](README.md) | [繁體中文](README.zh-TW.md)

# Mystina

Mystina 是為遊戲 **天外Online（Mystina Online）** 打造的同人攻略資料網站，使用 ASP.NET Core Razor Pages 開發。網站提供角色資料、裝備資訊、任務攻略、地圖、資源整理，以及社群留言板。

## 功能

- **角色** — 角色詳情、技能卡、被動技能卡、隱藏技能、裝備卡、符石、料理，以及角色計算機
- **裝備** — 裝備列表、特殊寶石，以及文字碎片
- **任務** — 任務列表、亞特蘭提斯、轉職，轉生，以及星任務
- **地圖** — 地圖列表，以及亞特蘭提斯地圖
- **資源** — 藥水資料、角色與裝備圖片，以及 Windows 10 延遲修正教學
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

複製 `appsettings.Example.json` 為 `appsettings.json`，並填入自己的設定值：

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

兩組連線字串各有用途：

- `MystinaConnection` — 隨原始碼提供的唯讀內容資料庫，位於 `files/database/mystina.db`。
- `MessageBoardConnection` — 可寫入的留言板資料庫。本機開發時請指向本地檔案，避免寫入正式留言板。

`appsettings.json` 已被 gitignore，因此本機設定不會被提交。所有設定也可以用環境變數覆寫，階層以 `__` 分隔——例如 `ConnectionStrings__MessageBoardConnection`，下方的 Docker 設定即以此方式將留言板指向掛載的資料庫。

### 本機執行

```bash
dotnet restore
dotnet run
```

接著即可於 <http://localhost:5000> 瀏覽網站。

Mystina 啟動時若找不到設定的留言板資料庫，會自動建立父目錄、SQLite 檔案與 `Messages` 資料表。唯讀內容資料庫 `files/database/mystina.db` 則仍隨原始碼提供。

### 使用 Docker 執行

建立執行階段設定：

```bash
cp appsettings.Example.json appsettings.json
```

請編輯 `appsettings.json`，並依執行環境檢查 `Docker/compose.yaml` 中的主機資料庫路徑。`appsettings.json` 已加入 `.gitignore`，因此本機設定與密鑰不會被提交；`.dockerignore` 也會避免將它包進映像檔。Compose 會將 `appsettings.json` 以唯讀方式掛載至 `/app/appsettings.json`，並將可寫入的主機資料庫目錄掛載至 `/data`；連線字串環境變數會讓留言板使用 `/data/message-board.db`。

接著建置並執行：

```bash
docker compose -f Docker/compose.yaml up -d --build
```

此設定會將容器的 `8080` 埠發佈至主機的 `8080` 埠；若需使用其他主機埠，請修改 `Docker/compose.yaml` 中的 `ports` 對應。容器會以 .NET 映像檔提供的非 root `$APP_UID` 執行，請確認該使用者對主機資料庫目錄具有寫入權限。

## 授權

- 原始碼採用 [MIT License](LICENSE.txt) 授權。
- 網站內容除另有標示外，皆採用 [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/) 授權。
