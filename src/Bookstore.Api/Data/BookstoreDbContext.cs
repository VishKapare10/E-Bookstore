using Bookstore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Api.Data;

public class BookstoreDbContext : DbContext
{
    public BookstoreDbContext(DbContextOptions<BookstoreDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<GiftPoint> GiftPoints => Set<GiftPoint>();
    public DbSet<GiftPointTransaction> GiftPointTransactions => Set<GiftPointTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User indexes
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Relationships
        modelBuilder.Entity<Cart>()
            .HasMany(c => c.Items)
            .WithOne(i => i.Cart)
            .HasForeignKey(i => i.CartId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Order>()
            .HasMany(o => o.Items)
            .WithOne(i => i.Order)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Payment)
            .WithOne(p => p.Order)
            .HasForeignKey<Payment>(p => p.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public static void SeedData(BookstoreDbContext context)
    {
        if (context.Users.Any()) return;

        // 1. Users (Password: password123)
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");

        var user1 = new User
        {
            Id = 1,
            Username = "john_doe",
            Email = "john.doe@example.com",
            Password = passwordHash,
            FullName = "John Doe",
            Phone = "+91-9876543210",
            Role = "ROLE_CUSTOMER",
            CreatedAt = DateTime.UtcNow
        };

        var user2 = new User
        {
            Id = 2,
            Username = "sarah_smith",
            Email = "sarah.smith@example.com",
            Password = passwordHash,
            FullName = "Sarah Smith",
            Phone = "+91-9876543211",
            Role = "ROLE_CUSTOMER",
            CreatedAt = DateTime.UtcNow
        };

        context.Users.AddRange(user1, user2);
        context.SaveChanges();

        // 2. Addresses
        var addr1 = new Address
        {
            Id = 1,
            UserId = 1,
            RecipientName = "John Doe",
            Street = "42 Embassy Tech Village, Outer Ring Road",
            City = "Bengaluru",
            State = "Karnataka",
            PostalCode = "560103",
            Country = "India",
            IsDefault = true
        };

        context.Addresses.Add(addr1);
        context.SaveChanges();

        // 3. Categories
        var catCloud = new Category { Id = 1, Name = "Cloud & DevOps", Description = "Books on Cloud Architecture, Kubernetes & CI/CD", Icon = "cloud" };
        var catAi = new Category { Id = 2, Name = "Artificial Intelligence", Description = "Machine Learning, Deep Learning, LLMs & Generative AI", Icon = "cpu" };
        var catSe = new Category { Id = 3, Name = "Software Engineering", Description = "System Design, Clean Code, Data Structures & Java", Icon = "code" };
        var catFic = new Category { Id = 4, Name = "Fiction & Literature", Description = "Bestselling fiction novels, mystery and modern literature", Icon = "book-open" };
        var catBiz = new Category { Id = 5, Name = "Business & Leadership", Description = "Strategy, Agile transformation & Tech Leadership", Icon = "briefcase" };

        context.Categories.AddRange(catCloud, catAi, catSe, catFic, catBiz);
        context.SaveChanges();

        // 4. Authors
        var authFowler = new Author { Id = 1, Name = "Martin Fowler", PublisherBrand = "O'Reilly Media" };
        var authBob = new Author { Id = 2, Name = "Robert C. Martin (Uncle Bob)", PublisherBrand = "Prentice Hall" };
        var authNewman = new Author { Id = 3, Name = "Sam Newman", PublisherBrand = "O'Reilly Media" };
        var authNg = new Author { Id = 4, Name = "Andrew Ng", PublisherBrand = "MIT Press" };
        var authDoyle = new Author { Id = 5, Name = "Arthur Conan Doyle", PublisherBrand = "Penguin Classics" };
        var authKim = new Author { Id = 6, Name = "Gene Kim", PublisherBrand = "IT Revolution Press" };

        context.Authors.AddRange(authFowler, authBob, authNewman, authNg, authDoyle, authKim);
        context.SaveChanges();

        // 5. Products
        var p1 = new Product
        {
            Id = 1,
            Title = "Building Microservices: Designing Fine-Grained Systems",
            Isbn = "978-1492034025",
            Description = "Comprehensive guide to distributed architecture, service communication, and cloud native deployment patterns.",
            Price = 45.99m,
            DiscountPercent = 10.00m,
            StockQuantity = 50,
            CategoryId = 1,
            AuthorId = 3,
            Brand = "O'Reilly Media",
            ImageUrl = "https://images.unsplash.com/photo-1544716278-ca5e3f4abd8c?w=400",
            Rating = 4.8m,
            DeliveryDays = 2,
            IsFeatured = true
        };

        var p2 = new Product
        {
            Id = 2,
            Title = "Clean Code: A Handbook of Agile Software Craftsmanship",
            Isbn = "978-0132350884",
            Description = "Even bad code can function. But if code isn't clean, it can bring a development organization to its knees.",
            Price = 39.50m,
            DiscountPercent = 15.00m,
            StockQuantity = 40,
            CategoryId = 3,
            AuthorId = 2,
            Brand = "Prentice Hall",
            ImageUrl = "https://images.unsplash.com/photo-1532012197267-da84d127e765?w=400",
            Rating = 4.9m,
            DeliveryDays = 3,
            IsFeatured = true
        };

        var p3 = new Product
        {
            Id = 3,
            Title = "Designing Data-Intensive Applications",
            Isbn = "978-1449373320",
            Description = "The big ideas behind reliable, scalable, and maintainable data systems in modern cloud environments.",
            Price = 49.99m,
            DiscountPercent = 5.00m,
            StockQuantity = 30,
            CategoryId = 1,
            AuthorId = 1,
            Brand = "O'Reilly Media",
            ImageUrl = "https://images.unsplash.com/photo-1512820790803-83ca734da794?w=400",
            Rating = 4.9m,
            DeliveryDays = 2,
            IsFeatured = true
        };

        var p4 = new Product
        {
            Id = 4,
            Title = "Deep Learning with Python & PyTorch",
            Isbn = "978-1617294433",
            Description = "Practical guide to modern Neural Networks, Transformers, and Generative Models for practitioners.",
            Price = 54.00m,
            DiscountPercent = 12.00m,
            StockQuantity = 25,
            CategoryId = 2,
            AuthorId = 4,
            Brand = "MIT Press",
            ImageUrl = "https://images.unsplash.com/photo-1516979187457-637abb4f9353?w=400",
            Rating = 4.7m,
            DeliveryDays = 3,
            IsFeatured = true
        };

        var p5 = new Product
        {
            Id = 5,
            Title = "The Phoenix Project: A Novel about IT & DevOps",
            Isbn = "978-1942788294",
            Description = "A captivating business novel illustrating DevOps principles and team transformations.",
            Price = 24.99m,
            DiscountPercent = 20.00m,
            StockQuantity = 60,
            CategoryId = 5,
            AuthorId = 6,
            Brand = "IT Revolution Press",
            ImageUrl = "https://images.unsplash.com/photo-1497633762265-9d179a990aa6?w=400",
            Rating = 4.8m,
            DeliveryDays = 1,
            IsFeatured = true
        };

        var p6 = new Product
        {
            Id = 6,
            Title = "Generative AI on AWS & Hybrid Cloud",
            Isbn = "978-1098159221",
            Description = "Build production-ready LLM pipelines, RAG systems, and AI Agents in enterprise cloud environments.",
            Price = 58.00m,
            DiscountPercent = 8.00m,
            StockQuantity = 20,
            CategoryId = 2,
            AuthorId = 4,
            Brand = "O'Reilly Media",
            ImageUrl = "https://images.unsplash.com/photo-1524995997946-a1c2e315a42f?w=400",
            Rating = 4.6m,
            DeliveryDays = 2,
            IsFeatured = false
        };

        var p7 = new Product
        {
            Id = 7,
            Title = "The Complete Sherlock Holmes",
            Isbn = "978-0143107125",
            Description = "The complete treasury of mystery tales featuring London's legendary consulting detective.",
            Price = 19.99m,
            DiscountPercent = 25.00m,
            StockQuantity = 80,
            CategoryId = 4,
            AuthorId = 5,
            Brand = "Penguin Classics",
            ImageUrl = "https://images.unsplash.com/photo-1476275466078-4007374efbbe?w=400",
            Rating = 4.9m,
            DeliveryDays = 4,
            IsFeatured = false
        };

        context.Products.AddRange(p1, p2, p3, p4, p5, p6, p7);
        context.SaveChanges();

        // 6. Gift Points Account (500 starter points)
        var gp1 = new GiftPoint { Id = 1, UserId = 1, AvailablePoints = 1250, LifetimePoints = 2500 };
        var gp2 = new GiftPoint { Id = 2, UserId = 2, AvailablePoints = 500, LifetimePoints = 500 };

        context.GiftPoints.AddRange(gp1, gp2);
        context.SaveChanges();

        // 7. Initial Historical Orders for Buy In Again and Cancel tests
        var pastOrder = new Order
        {
            Id = 1,
            OrderNumber = "ORD-2026-89412",
            UserId = 1,
            AddressId = 1,
            TotalAmount = 85.49m,
            DiscountAmount = 10.00m,
            PointsRedeemed = 500,
            FinalAmount = 70.49m,
            Status = "DELIVERED",
            TentativeDeliveryDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-7)),
            CreatedAt = DateTime.UtcNow.AddDays(-10)
        };

        var recentOrder = new Order
        {
            Id = 2,
            OrderNumber = "ORD-2026-90234",
            UserId = 1,
            AddressId = 1,
            TotalAmount = 49.99m,
            DiscountAmount = 2.50m,
            PointsRedeemed = 0,
            FinalAmount = 47.49m,
            Status = "PROCESSING",
            TentativeDeliveryDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)),
            CreatedAt = DateTime.UtcNow.AddHours(-6) // within 48h
        };

        context.Orders.AddRange(pastOrder, recentOrder);
        context.SaveChanges();

        var item1 = new OrderItem { Id = 1, OrderId = 1, ProductId = 1, ProductTitle = p1.Title, Quantity = 1, UnitPrice = 45.99m, Subtotal = 45.99m };
        var item2 = new OrderItem { Id = 2, OrderId = 1, ProductId = 2, ProductTitle = p2.Title, Quantity = 1, UnitPrice = 39.50m, Subtotal = 39.50m };
        var item3 = new OrderItem { Id = 3, OrderId = 2, ProductId = 3, ProductTitle = p3.Title, Quantity = 1, UnitPrice = 49.99m, Subtotal = 49.99m };

        context.OrderItems.AddRange(item1, item2, item3);

        var pay1 = new Payment { Id = 1, OrderId = 1, TransactionId = "TXN-984128319", PaymentMethod = "CREDIT_CARD", Amount = 70.49m, Status = "COMPLETED", PaymentDate = DateTime.UtcNow.AddDays(-10) };
        var pay2 = new Payment { Id = 2, OrderId = 2, TransactionId = "TXN-984192031", PaymentMethod = "UPI", Amount = 47.49m, Status = "COMPLETED", PaymentDate = DateTime.UtcNow.AddHours(-6) };

        context.Payments.AddRange(pay1, pay2);
        context.SaveChanges();
    }
}
