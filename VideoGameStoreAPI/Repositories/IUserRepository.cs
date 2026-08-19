using VideoGameStoreAPI.Models;

namespace VideoGameStoreAPI.Repositories
{
    public interface IUserRepository
    {
        // Custom method to fetch a user along with their one-to-one cart and many-to-many items
        Task<User?> GetUserWithCartAsync(int userId);
        
        // Custom method to look up a user by their email address
        Task<User?> GetUserByEmailAsync(string email);

        Task<List<User?>> GetAllAsync();

        Task<User?> GetByIdAsync(int userId);
    }
}