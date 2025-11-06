using SQLite;
using API_Connected_Database_App.Models;

namespace API_Connected_Database_App.Repositories
{
    public class SqliteRepository : IRepository<Post>
    {
        private readonly SQLiteAsyncConnection _database;

        public SqliteRepository(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Post>().Wait();
        }

        public Task SaveAsync(Post item)
        {
            return _database.InsertAsync(item);
        }

        public Task<List<Post>> GetAllAsync()
        {
            return _database.Table<Post>().ToListAsync();
        }
    }
}
