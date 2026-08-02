using Dapper;
using Microsoft.Data.Sqlite;
using Mystina.Interfaces;
using Mystina.Models;

namespace Mystina.Repositorys
{
    public class MessageRepository : IMessageRepository
    {
        private readonly string connectionString;

        public MessageRepository(string connectionString) =>
            this.connectionString = connectionString;

        public async Task<Message> SelectMainMessageAsync(string guid)
        {

            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    try
                    {
                        return await conn.QueryFirstAsync<Message>("SELECT * FROM Messages WHERE ReplyGuid IS NULL AND @Guid=Guid;", new Message() { Guid = guid });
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

        public async Task<IEnumerable<Message>> SelectMainMessagesAsync()
        {

            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    return await conn.QueryAsync<Message>("SELECT * FROM Messages WHERE ReplyGuid IS NULL ORDER BY DateTime DESC;");
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<IEnumerable<BaseMessage>> SelectReplyMessagesAsync(string replyGuid)
        {

            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    return await conn.QueryAsync<BaseMessage>("SELECT * FROM Messages WHERE ReplyGuid=@ReplyGuid ORDER BY DateTime ASC;", new Message() { ReplyGuid = replyGuid });
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<int> WriteMessageAsync(Message message)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    return await conn.ExecuteAsync(
                        @"INSERT INTO Messages VALUES (@Username, @Topic, @Content, @IPAddress, @DateTime, @ReplyGuid, @Guid);",
                        message);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
