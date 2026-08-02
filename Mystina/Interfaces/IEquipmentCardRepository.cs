using Mystina.Models;

namespace Mystina.Interfaces
{
    public interface IEquipmentCardRepository
    {
        Task<IEnumerable<EquipmentCard>> SelectEquipmentCardsAsync();
        Task<IEnumerable<EquipmentCard>> SelectEquipmentCardsByNameAsync(string name, bool byKeywork = false);
        Task<IEnumerable<EquipmentCard>> SelectEquipmentCardsByHeroGuidAsync(string guid);
        Task<EquipmentCard> SelectEquipmentCardByGuidAsync(string guid);
    }
}
