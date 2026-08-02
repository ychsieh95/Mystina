namespace Mystina.Models
{
    public class Message : BaseMessage
    {
        public List<BaseMessage> Replys { get; set; }
    }

    public class BaseMessage
    {
        public string Username { get; set; }

        public string Topic { get; set; }

        public string Content { get; set; }

        public string IPAddress { get; set; }

        public DateTime DateTime { get; set; }

        public PermissionType Permission { get; set; }

        public string ReplyGuid { get; set; }

        public string Guid { get; set; }
    }

    public enum PermissionType
    {
        Normal,
        Admin
    }
}
