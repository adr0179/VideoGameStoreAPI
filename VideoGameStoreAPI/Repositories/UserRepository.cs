using Microsoft.EntityFrameworkCore;
using VideoGameStoreAPI.Data;
using VideoGameStoreAPI.Models;

namespace VideoGameStoreAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly VideoGameStoreDBContext _context;

        // We pass the context to the base GenericRepository so it can handle basic CRUD
        public UserRepository(VideoGameStoreDBContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserWithCartAsync(int userId)
        {
            // Use Entity Framework's .Include() to eagerly load related data
            return await _context.Users
                .Include(u => u.UserCart) // Includes the Cart model[cite: 1, 3]
                .ThenInclude(c => c.Items) // Includes the Items inside that Cart[cite: 1, 2]
                .FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<List<User?>> GetAllAsync()
        {
            var users = await _context.Users.Include(u => u.UserCart).ThenInclude(c => c.Items).ToListAsync();
            return users;
        }

        public async Task<User?> GetByIdAsync(int userId)
        {
            return await _context.Users.FindAsync(userId);
        }
    }
}