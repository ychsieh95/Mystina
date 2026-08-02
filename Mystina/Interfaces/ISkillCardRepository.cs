using Mystina.Models;

namespace Mystina.Interfaces
{
    public interface ISkillCardRepository
    {
        Task<IEnumerable<SkillCard>> SelectSkillCardsAsync();
        Task<IEnumerable<SkillCard>> SelectSkillCardsByNameAsync(string name, bool byKeywork = false);
        Task<SkillCard> SelectSkillCardByGuidAsync(string guid);
    }
}
