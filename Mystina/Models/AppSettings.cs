namespace Mystina.Models
{
    public class AppSettings
    {
        public ConnectionStrings ConnectionStrings { get; set; }

        public HCaptcha HCaptcha { get; set; }

        public TelegramNotify TelegramNotify { get; set; }
    }

    public class ConnectionStrings
    {
        public string MystinaConnection { get; set; }

        public string MessageBoardConnection { get; set; }
    }

    public class HCaptcha
    {
        public string SiteKey { get; set; }

        public string Secret { get; set; }
    }

    public class TelegramNotify
    {
        public string BotToken { get; set; }

        public string ChannelId { get; set; }
    }
}
