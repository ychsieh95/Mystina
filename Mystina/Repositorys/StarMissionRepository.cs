using Dapper;
using Microsoft.Data.Sqlite;
using Mystina.Interfaces;
using Mystina.Models;

namespace Mystina.Repositorys
{
    public class StarMissionRepository : IStarMissionRepository
    {
        private readonly string connectionString;

        public StarMissionRepository(string connectionString) =>
            this.connectionString = connectionString;

        public async Task<IEnumerable<StarMission>> SelectStarMissionsAsync()
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    return await conn.QueryAsync<StarMission>("SELECT * FROM StarMissions WHERE 1=1;");
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<IEnumerable<StarMission>> SelectStarMissionsByStarTypeAsync(string starType, bool byKeywork = false)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    if (byKeywork)
                        return await conn.QueryAsync<StarMission>("SELECT * FROM StarMissions WHERE starType LIKE @StarType;", new StarMission() { StarType = $"%{starType}%" });
                    else
                        return await conn.QueryAsync<StarMission>("SELECT * FROM StarMissions WHERE starType=@StarType;", new StarMission() { StarType = starType });
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<StarMission> SelectStarMissionByGuidAsync(string guid)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    return await conn.QueryFirstAsync<StarMission>("SELECT * FROM StarMissions WHERE Guid=@Guid;", new StarMission() { Guid = guid });
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
