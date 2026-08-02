using Dapper;
using Microsoft.Data.Sqlite;
using Mystina.Interfaces;
using Mystina.Models;

namespace Mystina.Repositorys
{
    public class PassiveSkillCardRepository : IPassiveSkillCardRepository
    {
        private readonly string connectionString;

        public PassiveSkillCardRepository(string connectionString) =>
            this.connectionString = connectionString;

        public async Task<IEnumerable<PassiveSkillCard>> SelectPassiveSkillCardsAsync()
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    return await conn.QueryAsync<PassiveSkillCard>("SELECT * FROM PassiveSkillCards WHERE 1=1;");
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<IEnumerable<PassiveSkillCard>> SelectPassiveSkillCardsByNameAsync(string name, bool byKeywork = false)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    if (byKeywork)
                        return await conn.QueryAsync<PassiveSkillCard>("SELECT * FROM PassiveSkillCards WHERE Name LIKE @Name;", new PassiveSkillCard() { Name = $"%{name}%" });
                    else
                        return await conn.QueryAsync<PassiveSkillCard>("SELECT * FROM PassiveSkillCards WHERE Name=@Name;", new PassiveSkillCard() { Name = name });
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<PassiveSkillCard> SelectPassiveSkillCardByGuidAsync(string guid)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    return await conn.QueryFirstAsync<PassiveSkillCard>("SELECT * FROM PassiveSkillCards WHERE Guid=@Guid;", new PassiveSkillCard() { Guid = guid });
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
