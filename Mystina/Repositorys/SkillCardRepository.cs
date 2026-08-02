using Dapper;
using Microsoft.Data.Sqlite;
using Mystina.Interfaces;
using Mystina.Models;

namespace Mystina.Repositorys
{
    public class SkillCardRepository : ISkillCardRepository
    {
        private readonly string connectionString;

        public SkillCardRepository(string connectionString) =>
            this.connectionString = connectionString;

        public async Task<IEnumerable<SkillCard>> SelectSkillCardsAsync()
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    return await conn.QueryAsync<SkillCard>("SELECT * FROM SkillCards WHERE 1=1;");
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<IEnumerable<SkillCard>> SelectSkillCardsByNameAsync(string name, bool byKeywork = false)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    if (byKeywork)
                        return await conn.QueryAsync<SkillCard>("SELECT * FROM SkillCards WHERE Name LIKE @Name;", new SkillCard() { Name = $"%{name}%" });
                    else
                        return await conn.QueryAsync<SkillCard>("SELECT * FROM SkillCards WHERE Name=@Name;", new SkillCard() { Name = name });
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<SkillCard> SelectSkillCardByGuidAsync(string guid)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    return await conn.QueryFirstAsync<SkillCard>("SELECT * FROM SkillCards WHERE Guid=@Guid;", new SkillCard() { Guid = guid });
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
