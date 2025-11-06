namespace API_Connected_Database_App.Repositories
{
    public interface IRepository<T>
    {
        Task SaveAsync(T item);
        Task<List<T>> GetAllAsync();
    }
}
