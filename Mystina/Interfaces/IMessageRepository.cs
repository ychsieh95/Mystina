using Mystina.Models;

namespace Mystina.Interfaces
{
    public interface IMessageRepository
    {
        Task<Message> SelectMainMessageAsync(string guid);
        Task<IEnumerable<Message>> SelectMainMessagesAsync();
        Task<IEnumerable<BaseMessage>> SelectReplyMessagesAsync(string guid);
        Task<int> WriteMessageAsync(Message message);
    }
}
