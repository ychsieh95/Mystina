using Dapper;
using Microsoft.Data.Sqlite;
using Mystina.Interfaces;
using Mystina.Models;

namespace Mystina.Repositorys
{
    public class HeroRepository : IHeroRepository
    {
        private readonly string connectionString;

        public HeroRepository(string connectionString) =>
            this.connectionString = connectionString;

        public async Task<IEnumerable<Hero>> SelectHerosAsync()
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    return await conn.QueryAsync<Hero>("SELECT * FROM Heros WHERE 1=1;");
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<IEnumerable<Hero>> SelectHerosByNameAsync(string name, bool byKeywork = false)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    if (byKeywork)
                        return await conn.QueryAsync<Hero>("SELECT * FROM Heros WHERE Name LIKE @Name;", new Hero() { Name = $"%{name}%" });
                    else
                        return await conn.QueryAsync<Hero>("SELECT * FROM Heros WHERE Name=@Name;", new Hero() { Name = name });
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<Hero> SelectHeroByGuidAsync(string guid)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    try
                    {
                        return await conn.QueryFirstAsync<Hero>("SELECT * FROM Heros WHERE Guid=@Guid;", new Hero() { Guid = guid });
                    }
                    catch (NullReferenceException)
                    {
                        return null;
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
