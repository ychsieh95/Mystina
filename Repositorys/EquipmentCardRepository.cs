using Dapper;
using Microsoft.Data.Sqlite;
using Mystina.Interfaces;
using Mystina.Models;

namespace Mystina.Repositorys
{
    public class EquipmentCardRepository : IEquipmentCardRepository
    {
        private readonly string connectionString;

        public EquipmentCardRepository(string connectionString) =>
            this.connectionString = connectionString;

        public async Task<IEnumerable<EquipmentCard>> SelectEquipmentCardsAsync()
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    return await conn.QueryAsync<EquipmentCard>("SELECT * FROM EquipmentCards WHERE 1=1;");
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<IEnumerable<EquipmentCard>> SelectEquipmentCardsByNameAsync(string name, bool byKeywork = false)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    if (byKeywork)
                        return await conn.QueryAsync<EquipmentCard>("SELECT * FROM EquipmentCards WHERE Name LIKE @Name;", new EquipmentCard() { Name = $"%{name}%" });
                    else
                        return await conn.QueryAsync<EquipmentCard>("SELECT * FROM EquipmentCards WHERE Name=@Name;", new EquipmentCard() { Name = name });
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<IEnumerable<EquipmentCard>> SelectEquipmentCardsByHeroGuidAsync(string guid)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    return await conn.QueryAsync<EquipmentCard>("SELECT * FROM EquipmentCards WHERE ExclusiveHeroGuid=@ExclusiveHeroGuid;", new EquipmentCard() { ExclusiveHeroGuid = guid });
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<EquipmentCard> SelectEquipmentCardByGuidAsync(string guid)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    return await conn.QueryFirstAsync<EquipmentCard>("SELECT * FROM EquipmentCards WHERE Guid=@Guid;", new EquipmentCard() { Guid = guid });
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
