using Mystina.Models;

namespace Mystina.Interfaces
{
    public interface IStarMissionRepository
    {
        Task<IEnumerable<StarMission>> SelectStarMissionsAsync();
        Task<IEnumerable<StarMission>> SelectStarMissionsByStarTypeAsync(string starType, bool byKeywork = false);
        Task<StarMission> SelectStarMissionByGuidAsync(string guid);
    }
}
