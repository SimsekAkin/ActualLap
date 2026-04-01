namespace MyWebStore.Models;

/// <summary>
/// The SeedData class is responsible for seeding the database with initial data.
/// It checks if there are any existing types, products, users, orders, or order details in the database, and if not, it adds a predefined set of data.
/// This ensures that the application has some data to work with when it is first run. The Initialize method is called during application startup to perform the seeding operation.
/// </summary>
public static class SeedData
{
    // This method seeds the database with initial data 
    public static void Initialize(AppDbContext context)
    {
        var random = new Random();

        // Check if there are any types in the database. If not, add some default types.
        if(!context.Types.Any())
        {
            context.Types.AddRange(
                new MyWebStore.Models.Entities.Type { Name = "Rose" },
                new MyWebStore.Models.Entities.Type { Name = "Tulip" },
                new MyWebStore.Models.Entities.Type { Name = "Orchid" },
                new MyWebStore.Models.Entities.Type { Name = "Lily" },
                new MyWebStore.Models.Entities.Type { Name = "Daisy" },
                new MyWebStore.Models.Entities.Type { Name = "Sunflower" },
                new MyWebStore.Models.Entities.Type { Name = "Carnation" },
                new MyWebStore.Models.Entities.Type { Name = "Lavender" }
            );

            context.SaveChanges();
        }

        // Check if there are any products in the database. If not, add some default products.
        if (!context.Products.Any())
        {
            context.Products.AddRange(
                // Roses (4)
                new Product { Name = "Red Rose Bouquet", Price = 12.99m, Description = "Beautiful red roses, perfect for romance", TypeId = 1, ImageUrl = "redresobouquet.jpg.jpg" },
                new Product { Name = "Yellow Rose Bundle", Price = 10.99m, Description = "Fresh yellow roses expressing joy", TypeId = 1, ImageUrl = "yellowrose.jpg" },
                new Product { Name = "White Rose Arrangement", Price = 14.99m, Description = "Elegant white roses for special occasions", TypeId = 1, ImageUrl = "whiterose.jpeg" },
                new Product { Name = "Pink Rose Mix", Price = 11.99m, Description = "Soft pink roses with green foliage", TypeId = 1, ImageUrl = "pinkrose.jpeg" },
                
                // Tulips (3)
                new Product { Name = "Red Tulip Collection", Price = 8.99m, Description = "Vibrant red tulips from spring gardens", TypeId = 2, ImageUrl = "redtulip.jpeg" },
                new Product { Name = "Yellow Tulip Bundle", Price = 7.99m, Description = "Bright yellow tulips bringing warmth", TypeId = 2, ImageUrl = "yellowtulip.jpg" },
                new Product { Name = "Purple Tulip Set", Price = 9.99m, Description = "Rare purple tulips with unique charm", TypeId = 2 },
                
                // Orchids (3)
                new Product { Name = "Purple Orchid Premium", Price = 14.99m, Description = "Exotic purple orchids lasting weeks", TypeId = 3 },
                new Product { Name = "White Orchid Elegance", Price = 15.99m, Description = "Pure white orchids, the ultimate luxury", TypeId = 3, ImageUrl = "whiteorchid.jpg" },
                new Product { Name = "Pink Orchid Delicate", Price = 13.99m, Description = "Soft pink orchids with subtle fragrance", TypeId = 3 },
                
                // Lilies (3)
                new Product { Name = "Pink Lily Arrangement", Price = 12.99m, Description = "Stunning pink lilies, long-lasting beauty", TypeId = 4 },
                new Product { Name = "White Lily Premium", Price = 13.99m, Description = "Pure white lilies, symbol of innocence", TypeId = 4 },
                new Product { Name = "Red Lily Passion", Price = 12.49m, Description = "Deep red lilies with bold presence", TypeId = 4, ImageUrl = "redlily.jpg" },
                
                // Daisies (2)
                new Product { Name = "White Daisy Bundle", Price = 6.99m, Description = "Classic white daisies, cheerful and fresh", TypeId = 5, ImageUrl = "whitedaisy.jpg" },
                new Product { Name = "Yellow Daisy Joy", Price = 6.49m, Description = "Bright yellow daisies spreading happiness", TypeId = 5, ImageUrl = "pinkdaisy.jpg" },
                
                // Sunflowers (2)
                new Product { Name = "Golden Sunflower", Price = 9.99m, Description = "Large golden sunflowers, symbol of summer", TypeId = 6 },
                new Product { Name = "Sunflower Bouquet", Price = 10.99m, Description = "Multiple sunflowers in stunning arrangement", TypeId = 6, ImageUrl = "sunflowerbouquet.jpg" },
                
                // Carnations (2)
                new Product { Name = "Red Carnation Bundle", Price = 8.49m, Description = "Classic red carnations, long-lasting color", TypeId = 7, ImageUrl = "redcarnation.jpg" },
                new Product { Name = "Pink Carnation Mix", Price = 7.99m, Description = "Soft pink carnations, affordable elegance", TypeId = 7 },
                
                // Lavender (2)
                new Product { Name = "Purple Lavender Bundle", Price = 11.99m, Description = "Fragrant purple lavender, soothing aroma", TypeId = 8, ImageUrl = "purplelavander.jpg" },
                new Product { Name = "Dried Lavender Bouquet", Price = 9.99m, Description = "Dried lavender lasting for months", TypeId = 8, ImageUrl = "driedlavander.jpg" }
            );
        }


        // Check if default users exist in the database. If not, add missing users.
        var defaultUsers = new List<User>
        {
            new User { Username= "Admin", PasswordHash =  BCrypt.Net.BCrypt.HashPassword("Admin123"), IsAdmin = true, Email = "admin@example.com", Address="0 main street,wien,Austria" },
            new User { Username = "John Doe", PasswordHash =  BCrypt.Net.BCrypt.HashPassword("Password123"), IsAdmin=false, Email = "john.doe@example.com", Address="1 main street,wien,Austria"},
            new User { Username = "Jane Smith", PasswordHash =  BCrypt.Net.BCrypt.HashPassword("Password456"), IsAdmin=false, Email = "jane.smith@example.com", Address="2 main street,wien,Austria"},
            new User { Username = "Jane Doe", PasswordHash =  BCrypt.Net.BCrypt.HashPassword("Password789"), IsAdmin=false, Email = "jane.doe@example.com", Address="3 main street,wien,Austria"},
            new User { Username = "Michael Brown", PasswordHash =  BCrypt.Net.BCrypt.HashPassword("Password111"), IsAdmin=false, Email = "michael.brown@example.com", Address="4 main street,wien,Austria"},
            new User { Username = "Sarah Wilson", PasswordHash =  BCrypt.Net.BCrypt.HashPassword("Password222"), IsAdmin=false, Email = "sarah.wilson@example.com", Address="5 main street,wien,Austria"}
        };

        foreach (var user in defaultUsers)
        {
            if (!context.Users.Any(u => u.Email == user.Email))
            {
                context.Users.Add(user);
            }
        }

        context.SaveChanges();


        // Check if there are any orders in the database. If not, add some default orders 
        if(!context.Orders.Any())
        {
            var orders=new List<Order>();
            var defaultUserEmails = defaultUsers.Select(u => u.Email).ToList();
            var users = context.Users
                .Where(u => defaultUserEmails.Contains(u.Email))
                .Select(u => new { u.Id, u.Address })
                .ToList();

            if (users.Count == 0)
            {
                context.SaveChanges();
                return;
            }

            for (int i = 1; i <= 10; i++)
            {
                var selectedUser = users[random.Next(users.Count)];
                orders.Add(new Order
                {
                    OrderDate = DateTime.Now.AddDays(-random.Next(1, 31)), // Adds random order date within the last 30 days
                    Total = 0,                          // Total will be calculated later based on the order details
                    UserId = selectedUser.Id,
                    ShippingAddress = selectedUser.Address
                });
            }
            context.Orders.AddRange(orders);    
            context.SaveChanges(); // Save changes to generate order IDs for the order details    

            // Check if there are any order details in the database. If not, add some default order details for each order.
            var orderDetails=new List<OrderDetail>();
            var products = context.Products
                .Select(p => new { p.Id, p.Price })
                .ToList();

            if (products.Count == 0)
            {
                context.SaveChanges();
                return;
            }

            foreach (var order in context.Orders) // Iterate through each order in the database to create order details for each order(context.Orders=queryable) 
            {
                int numberOfProducts = random.Next(1, 4); // Each order will have between 1 and 3 order details
                decimal orderTotal = 0; // Initialize order total, to calculate the total amount for the order

                for (int i = 0; i < numberOfProducts; i++)
                {   
                    var product = products[random.Next(products.Count)];
                    int productId = product.Id;
                    decimal unitPrice = product.Price;
                    int quantity = random.Next(1, 4);

                    orderDetails.Add(new OrderDetail
                    {
                        OrderId = order.Id,                  // Associates the order detail with the current order
                        ProductId = productId,               // Adds random product from all 20 products
                        Quantity = quantity,                 // Adds random quantity between 1 and 3
                    });

                    orderTotal += unitPrice * quantity; // Update the order total
                }
                order.Total = orderTotal; // Set the total amount for the order
            }
            context.OrderDetails.AddRange(orderDetails);
        }
        context.SaveChanges();
    }
}