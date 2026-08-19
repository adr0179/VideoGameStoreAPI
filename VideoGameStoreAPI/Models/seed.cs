using VideoGameStoreAPI.Models;

namespace VideoGameStoreAPI.Data
{
    public static class DatabaseSeeder
    {
        public static void Seed(VideoGameStoreDBContext context)
        {
            // Stop if data already exists in the database
            if (context.Users.Any() || context.Items.Any())
            {
                return;
            }

            var random = new Random();

            // 1. Create Random Items
            var items = new List<Item>
            {
                new Item { Name = "Cyber City 2099", Price = 59.99m, Type = "RPG", Description = "A futuristic role-playing game." },
                new Item { Name = "Galactic Warfare", Price = 39.99m, Type = "FPS", Description = "Multiplayer space shooter." },
                new Item { Name = "Drift King", Price = 29.99m, Type = "Racing", Description = "Street racing simulator." },
                new Item { Name = "Fantasy Quest", Price = 49.99m, Type = "Adventure", Description = "Explore a magical realm." },
                new Item { Name = "Block Builder", Price = 19.99m, Type = "Sandbox", Description = "Build and survive." }
            };

            context.Items.AddRange(items);
            context.SaveChanges(); // Save to generate ItemIds

            // 2. Create Random Users and assign them Carts with Items
            var firstNames = new[] { "Alex", "Jordan", "Taylor", "Morgan", "Casey" };
            var lastNames = new[] { "Smith", "Johnson", "Williams", "Brown", "Jones" };

            var users = new List<User>();

            for (int i = 0; i < 5; i++)
            {
                var firstName = firstNames[random.Next(firstNames.Length)];
                var lastName = lastNames[random.Next(lastNames.Length)];

                var user = new User
                {
                    FullName = $"{firstName} {lastName}",
                    Email = $"{firstName.ToLower()}.{lastName.ToLower()}@example.com",
                    Phone = $"555-010{i}",
                    Password = "Password123!", // Note: In a real app, ensure passwords are hashed
                    Address = $"{random.Next(100, 999)} Main St",
                    DateJoined = DateTime.Now.AddDays(-random.Next(1, 365)),
                    UserCart = new Cart() // Initialize the one-to-one cart
                };

                // 3. Add random items to the user's cart
                int numItemsToBuy = random.Next(1, 4); // 1 to 3 items per cart
                for (int j = 0; j < numItemsToBuy; j++)
                {
                    var randomItem = items[random.Next(items.Count)];
                    
                    // Prevent adding duplicates to the same cart
                    if (!user.UserCart.Items.Contains(randomItem))
                    {
                        user.UserCart.Items.Add(randomItem);
                        
                        // Note: TotalPrice is an int in your Cart model, but Item Price is decimal.
                        // We cast it to int here to match your model structure.
                        user.UserCart.TotalPrice += (int)randomItem.Price; 
                    }
                }

                users.Add(user);
            }

            context.Users.AddRange(users);
            context.SaveChanges();
        }
    }
}