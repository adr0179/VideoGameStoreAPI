using Microsoft.AspNetCore.Mvc;
using VideoGameStoreAPI.Models;
using VideoGameStoreAPI.Repositories;

namespace VideoGameStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        // Inject the specific user repository
        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // GET: api/users
        // Retrieves all users using the base generic repository method
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userRepository.GetAllAsync();
            return Ok(users);
        }

        // GET: api/users/5
        // Retrieves a single user by their ID using the base generic repository method
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            
            if (user == null)
            {
                return NotFound(new { message = $"User with ID {id} not found." });
            }

            return Ok(user);
        }

        // GET: api/users/5/cart
        // Retrieves a user and eagerly loads their Cart and Items using the custom repository method
        [HttpGet("{id}/cart")]
        public async Task<IActionResult> GetUserWithCart(int id)
        {
            var user = await _userRepository.GetUserWithCartAsync(id);
            
            if (user == null)
            {
                return NotFound(new { message = $"User with ID {id} not found." });
            }

            return Ok(user);
        }

        // GET: api/users/email/alex.smith@example.com
        // Retrieves a user by their email address using the custom repository method
        [HttpGet("email/{email}")]
        public async Task<IActionResult> GetUserByEmail(string email)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            
            if (user == null)
            {
                return NotFound(new { message = $"User with email '{email}' not found." });
            }

            return Ok(user);
        }
    }
}