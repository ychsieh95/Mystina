using Dapper;
using Microsoft.Data.Sqlite;
using Mystina.Interfaces;
using Mystina.Models;

namespace Mystina.Repositorys
{
    public class QuestRepository : IQuestRepository
    {
        private readonly string connectionString;

        public QuestRepository(string connectionString) =>
            this.connectionString = connectionString;

        public async Task<IEnumerable<Quest>> SelectQuestsAsync()
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    return await conn.QueryAsync<Quest>("SELECT * FROM Quests WHERE 1=1;");
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<Quest> SelectQuestByGuidAsync(string guid)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    return await conn.QueryFirstAsync<Quest>("SELECT * FROM Quests WHERE Guid=@Guid;", new Quest() { Guid = guid });
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
