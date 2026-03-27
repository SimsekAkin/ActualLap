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
                new MyWebStore.Models.Entities.Type { Name = "Daisy" }
            );

            context.SaveChanges();
        }

        // Check if there are any products in the database. If not, add some default products.
        if (!context.Products.Any())
        {
            context.Products.AddRange(
                new Product { Name = "Red Rose", Price = 9.99m, TypeId = 1 },
                new Product { Name = "Yellow Tulip", Price = 7.99m, TypeId = 2 },
                new Product { Name = "Purple Orchid", Price = 14.99m, TypeId = 3 },
                new Product { Name = "Pink Lily", Price = 12.99m, TypeId = 4 },
                new Product { Name = "White Daisy", Price = 6.99m, TypeId = 5 }
            );
        }


        // Check if default users exist in the database. If not, add missing users.
        var defaultUsers = new List<User>
        {
            new User { Username= "Admin", PasswordHash =  BCrypt.Net.BCrypt.HashPassword("Admin123"), IsAdmin = true, Email = "admin@example.com", Address="0 main street,wien,Austria" },
            new User { Username = "John Doe", PasswordHash =  BCrypt.Net.BCrypt.HashPassword("Password123"), IsAdmin=false, Email = "john.doe@example.com", Address="1 main street,wien,Austria"},
            new User { Username = "Jane Smith", PasswordHash =  BCrypt.Net.BCrypt.HashPassword("Password456"), IsAdmin=false, Email = "jane.smith@example.com", Address="2 main street,wien,Austria"},
            new User { Username = "Jane Doe", PasswordHash =  BCrypt.Net.BCrypt.HashPassword("Password789"), IsAdmin=false, Email = "jane.doe@example.com", Address="3 main street,wien,Austria"}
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
            var userIds = context.Users
                .Where(u => defaultUserEmails.Contains(u.Email))
                .Select(u => u.Id)
                .ToList();

            if (userIds.Count == 0)
            {
                context.SaveChanges();
                return;
            }

            for (int i = 1; i <= 20; i++)
            {
                orders.Add(new Order
                {
                    OrderDate = DateTime.Now.AddDays(-random.Next(1, 31)), // Adds random order date within the last 30 days
                    Total = 0,                          // Total will be calculated later based on the order details
                    UserId = userIds[random.Next(userIds.Count)]
                });
            }
            context.Orders.AddRange(orders);    
            context.SaveChanges(); // Save changes to generate order IDs for the order details    

            // Check if there are any order details in the database. If not, add some default order details for each order.
            var orderDetails=new List<OrderDetail>();
            var defaultProductNames = new[]
            {
                "Red Rose",
                "Yellow Tulip",
                "Purple Orchid",
                "Pink Lily",
                "White Daisy"
            };

            var products = context.Products
                .Where(p => defaultProductNames.Contains(p.Name))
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
                        ProductId = productId,               // Adds random product id between 1 and 5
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

/*
Alternative hardcoded scenario for exam practice (compatible with seeded Types/Products/Users):

Products assumed by default seed:
1: Red Rose (9.99), 2: Yellow Tulip (7.99), 3: Purple Orchid (14.99), 4: Pink Lily (12.99), 5: White Daisy (6.99)

if (!context.Orders.Any() && !context.OrderDetails.Any())
{
    var orders = new List<Order>
    {
        new Order { OrderDate = DateTime.Now.AddDays(-1), Total = 26.97m, UserId = 1 },
        new Order { OrderDate = DateTime.Now.AddDays(-2), Total = 36.96m, UserId = 2 },
        new Order { OrderDate = DateTime.Now.AddDays(-3), Total = 38.96m, UserId = 3 },
        new Order { OrderDate = DateTime.Now.AddDays(-4), Total = 33.97m, UserId = 4 }
    };

    context.Orders.AddRange(orders);
    context.SaveChanges();

    var orderDetails = new List<OrderDetail>
    {
        // Order 1 total = 2*9.99 + 1*6.99 = 26.97
        new OrderDetail { OrderId = orders[0].Id, ProductId = 1, Quantity = 2 },
        new OrderDetail { OrderId = orders[0].Id, ProductId = 5, Quantity = 1 },

        // Order 2 total = 3*7.99 + 1*12.99 = 36.96
        new OrderDetail { OrderId = orders[1].Id, ProductId = 2, Quantity = 3 },
        new OrderDetail { OrderId = orders[1].Id, ProductId = 4, Quantity = 1 },

        // Order 3 total = 1*14.99 + 1*9.99 + 2*6.99 = 38.96
        new OrderDetail { OrderId = orders[2].Id, ProductId = 3, Quantity = 1 },
        new OrderDetail { OrderId = orders[2].Id, ProductId = 1, Quantity = 1 },
        new OrderDetail { OrderId = orders[2].Id, ProductId = 5, Quantity = 2 },

        // Order 4 total = 2*12.99 + 1*7.99 = 33.97
        new OrderDetail { OrderId = orders[3].Id, ProductId = 4, Quantity = 2 },
        new OrderDetail { OrderId = orders[3].Id, ProductId = 2, Quantity = 1 }
    };

    context.OrderDetails.AddRange(orderDetails);
    context.SaveChanges();
}
*/

/*
hardcoded scenario for exam practice (compatible with seeded Types/Products/Users):
orders table and orderdetails table will be seeded with the following data:
Alternative hardcoded scenario #2 (shorter sample set):

if (!context.Orders.Any() && !context.OrderDetails.Any())
{
    var orders = new List<Order>
    {
        new Order { OrderDate = DateTime.Now.AddDays(-2), Total = 29.97m, UserId = 1 },
        new Order { OrderDate = DateTime.Now.AddDays(-1), Total = 46.96m, UserId = 2 }
    };

    context.Orders.AddRange(orders);
    context.SaveChanges();

    var orderDetails = new List<OrderDetail>
    {
        // Order 1 total = 3*9.99 = 29.97
        new OrderDetail { OrderId = orders[0].Id, ProductId = 1, Quantity = 3 },

        // Order 2 total = 2*14.99 + 1*9.99 + 1*6.99 = 46.96
        new OrderDetail { OrderId = orders[1].Id, ProductId = 3, Quantity = 2 },
        new OrderDetail { OrderId = orders[1].Id, ProductId = 1, Quantity = 1 },
        new OrderDetail { OrderId = orders[1].Id, ProductId = 5, Quantity = 1 }
    };

    context.OrderDetails.AddRange(orderDetails);
    context.SaveChanges();
}
*/