using Mystina.Models;

namespace Mystina.Interfaces
{
    public interface IQuestRepository
    {
        Task<IEnumerable<Quest>> SelectQuestsAsync();
        Task<Quest> SelectQuestByGuidAsync(string guid);
    }
}
