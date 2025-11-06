using API_Connected_Database_App.Models;

namespace API_Connected_Database_App.Services
{
    public interface IApiService
    {
        Task<List<Post>> GetPostsAsync();
    }
}
