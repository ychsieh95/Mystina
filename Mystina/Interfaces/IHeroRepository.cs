using Mystina.Models;

namespace Mystina.Interfaces
{
    public interface IHeroRepository
    {
        Task<IEnumerable<Hero>> SelectHerosAsync();
        Task<IEnumerable<Hero>> SelectHerosByNameAsync(string name, bool byKeywork = false);
        Task<Hero> SelectHeroByGuidAsync(string guid);
    }
}
