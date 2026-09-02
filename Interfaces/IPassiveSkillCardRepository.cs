using Mystina.Models;

namespace Mystina.Interfaces
{
    public interface IPassiveSkillCardRepository
    {
        Task<IEnumerable<PassiveSkillCard>> SelectPassiveSkillCardsAsync();
        Task<IEnumerable<PassiveSkillCard>> SelectPassiveSkillCardsByNameAsync(string name, bool byKeywork = false);
        Task<PassiveSkillCard> SelectPassiveSkillCardByGuidAsync(string guid);
    }
}
