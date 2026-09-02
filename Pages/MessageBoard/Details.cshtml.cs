using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using Mystina.Models;
using Mystina.Repositorys;

namespace Mystina.Pages.MessageBoard
{
    public class DetailsModel : PageModel
    {
        [BindProperty]
        public string Username { get; set; }
        [BindProperty]
        public new string Content { get; set; }
        [BindProperty]
        public string ReplyGuid { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Guid { get; set; }

        public Message Message { get; private set; }

        private readonly AppSettings appSettings;
        private readonly IHttpContextAccessor accessor;

        public DetailsModel(IOptions<AppSettings> appSettings, IHttpContextAccessor accessor)
        {
            this.appSettings = appSettings.Value;
            this.accessor = accessor;
        }

        public async Task OnGetAsync()
        {
            var messageRepository = new MessageRepository(appSettings.ConnectionStrings.MessageBoardConnection);
            Message = await messageRepository.SelectMainMessageAsync(Guid);
            if (Message == null)
                ModelState.AddModelError("Error", "錯誤的留言串編號");
            else
                Message.Replys = (await messageRepository.SelectReplyMessagesAsync(Message.Guid) ?? new List<BaseMessage>()) as List<BaseMessage>;

            ReplyGuid = Guid;
            ViewData["SiteKey"] = appSettings.HCaptcha.SiteKey;
        }

        public async Task OnPostAsync()
        {
            var messageRepository = new MessageRepository(appSettings.ConnectionStrings.MessageBoardConnection);

            Username = Username.Trim(' ');
            string userIpAddress = accessor.HttpContext.Connection.RemoteIpAddress.ToString();

            if (string.IsNullOrWhiteSpace(Username))
                ModelState.AddModelError("Error", "使用者名稱禁止為空");
            if (Username.Length > 20)
                ModelState.AddModelError("Error", $"使用者名稱不可超過 20 字元（目前共 {Username.Length} 字元）");
            else if (string.IsNullOrWhiteSpace(Content))
                ModelState.AddModelError("Error", "留言內容禁止為空");
            else if (Content.Length > 1000)
                ModelState.AddModelError("Error", $"留言內容長度不可超過 1000 字元（目前共 {Content.Length} 字元）");
            else if (!string.IsNullOrWhiteSpace(ReplyGuid) && await messageRepository.SelectMainMessageAsync(ReplyGuid) == null)
                ModelState.AddModelError("Error", "無指定可回覆留言");
            else if (!new Services.HCaptchaService().HCaptchaPassed(appSettings.HCaptcha.Secret, Request.Form["g-recaptcha-response"], userIpAddress))
                ModelState.AddModelError("Error", "機器人驗證失敗，請重新驗證");
            else
            {
                Message message = new Message()
                {
                    Username = Username,
                    Content = Content,
                    IPAddress = userIpAddress,
                    DateTime = DateTime.Now,
                    Permission = PermissionType.Normal,
                    ReplyGuid = ReplyGuid,
                    Guid = System.Guid.NewGuid().ToString()
                };

                if (await messageRepository.WriteMessageAsync(message) <= 0)
                    ModelState.AddModelError("Error", "回覆留言失敗");
                else
                {
                    Username = Content = ReplyGuid = "";
                    ModelState.Clear();
                    ModelState.AddModelError("Success", "回覆留言成功");

                    string telegramMessage = $"[Mystina] [MessageBoard] [NewReply]\n";
                    telegramMessage += $"Username: {message.Username}\n";
                    telegramMessage += $"Content: {message.Content}\n";
                    telegramMessage += $"IPAddress: {message.IPAddress}\n";
                    telegramMessage += $"DateTime: {message.DateTime}\n";
                    telegramMessage += $"Permission: {message.Permission}\n";
                    telegramMessage += $"ReplyGuid: {message.ReplyGuid}";
                    _ = new TelegramBot(botToken: appSettings.TelegramNotify.BotToken, channelId: appSettings.TelegramNotify.ChannelId).SendMessageByTelegramBotAsync(message: telegramMessage);
                }
            }

            Message = await messageRepository.SelectMainMessageAsync(Guid);
            if (Message == null)
                ModelState.AddModelError("Error", "錯誤的留言串編號");
            else
                Message.Replys = (await messageRepository.SelectReplyMessagesAsync(Message.Guid) ?? new List<BaseMessage>()) as List<BaseMessage>;

            ReplyGuid = Guid;
            ViewData["SiteKey"] = appSettings.HCaptcha.SiteKey;
        }
    }
}
