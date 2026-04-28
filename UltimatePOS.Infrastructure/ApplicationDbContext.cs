using Microsoft.EntityFrameworkCore;
using UltimatePOS.Core.Entities;

namespace UltimatePOS.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure decimal precision
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Sale>()
            .Property(s => s.TotalAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Sale>()
            .Property(s => s.Discount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Sale>()
            .Property(s => s.Subtotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<SaleItem>()
            .Property(si => si.UnitPrice)
            .HasPrecision(18, 2);

        // Seed data
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, NameEn = "General", NameAr = "عام" },
            new Category { Id = 2, NameEn = "Beverages", NameAr = "مشروبات" },
            new Category { Id = 3, NameEn = "Snacks", NameAr = "وجبات خفيفة" },
            new Category { Id = 4, NameEn = "Groceries", NameAr = "بقالة" }
        );

        modelBuilder.Entity<Product>().HasData(
            // Beverages (Category 2)
            new Product { Id = 1, CategoryId = 2, NameEn = "Mazoe Orange Crush 2L", NameAr = "مازوي برتقال 2 لتر", Price = 4.00m, StockQuantity = 17, SKU = "BEV001" },
            new Product { Id = 2, CategoryId = 2, NameEn = "Coca Cola 500ml", NameAr = "كوكا كولا 500 مل", Price = 1.50m, StockQuantity = 55, SKU = "BEV002" },
            new Product { Id = 7, CategoryId = 2, NameEn = "Pepsi 1L", NameAr = "ببسي 1 لتر", Price = 2.00m, StockQuantity = 30, SKU = "BEV003" },
            new Product { Id = 8, CategoryId = 2, NameEn = "Seven Up 500ml", NameAr = "سفن أب 500 مل", Price = 1.50m, StockQuantity = 40, SKU = "BEV004" },
            new Product { Id = 9, CategoryId = 2, NameEn = "Mineral Water 1.5L", NameAr = "مياه معدنية 1.5 لتر", Price = 1.00m, StockQuantity = 100, SKU = "BEV005" },
            new Product { Id = 10, CategoryId = 2, NameEn = "Apple Juice 1L", NameAr = "عصير تفاح 1 لتر", Price = 3.50m, StockQuantity = 20, SKU = "BEV006" },
            new Product { Id = 11, CategoryId = 2, NameEn = "Orange Juice 1L", NameAr = "عصير برتقال 1 لتر", Price = 3.50m, StockQuantity = 25, SKU = "BEV007" },
            new Product { Id = 12, CategoryId = 2, NameEn = "Coffee Beans 250g", NameAr = "حبوب قهوة 250 جرام", Price = 8.00m, StockQuantity = 15, SKU = "BEV008" },
            new Product { Id = 13, CategoryId = 2, NameEn = "Green Tea Box", NameAr = "علبة شاي أخضر", Price = 5.00m, StockQuantity = 50, SKU = "BEV009" },
            new Product { Id = 14, CategoryId = 2, NameEn = "Milk 1L", NameAr = "حليب 1 لتر", Price = 2.50m, StockQuantity = 12, SKU = "BEV010" },

            // Snacks (Category 3)
            new Product { Id = 3, CategoryId = 3, NameEn = "Lobels White Bread", NameAr = "خبز لوبلز أبيض", Price = 1.80m, StockQuantity = 6, SKU = "SNK001" },
            new Product { Id = 4, CategoryId = 3, NameEn = "Willards Chips 50g", NameAr = "ويلاردز شيبس 50 جرام", Price = 1.00m, StockQuantity = 36, SKU = "SNK002" },
            new Product { Id = 15, CategoryId = 3, NameEn = "Chocolate Bar", NameAr = "لوح شوكولاتة", Price = 2.50m, StockQuantity = 45, SKU = "SNK003" },
            new Product { Id = 16, CategoryId = 3, NameEn = "Biscuits Pack", NameAr = "بسكويت", Price = 3.00m, StockQuantity = 20, SKU = "SNK004" },
            new Product { Id = 17, CategoryId = 3, NameEn = "Peanuts 100g", NameAr = "فول سوداني 100 جرام", Price = 1.50m, StockQuantity = 60, SKU = "SNK005" },
            new Product { Id = 18, CategoryId = 3, NameEn = "Popcorn Bag", NameAr = "كيس فشار", Price = 2.00m, StockQuantity = 25, SKU = "SNK006" },
            new Product { Id = 19, CategoryId = 3, NameEn = "Cupcake", NameAr = "كب كيك", Price = 1.20m, StockQuantity = 15, SKU = "SNK007" },
            new Product { Id = 20, CategoryId = 3, NameEn = "Fruit Bar", NameAr = "لوح فواكه", Price = 2.00m, StockQuantity = 30, SKU = "SNK008" },
            new Product { Id = 21, CategoryId = 3, NameEn = "Gummy Bears", NameAr = "حلوى جيلي", Price = 1.80m, StockQuantity = 40, SKU = "SNK009" },
            new Product { Id = 22, CategoryId = 3, NameEn = "Pretzels", NameAr = "بريتزل", Price = 2.20m, StockQuantity = 18, SKU = "SNK010" },

            // Groceries (Category 4)
            new Product { Id = 5, CategoryId = 4, NameEn = "Mealie Meal 10kg", NameAr = "دقيق ذرة 10 كيلو", Price = 12.00m, StockQuantity = 6, SKU = "GRC001" },
            new Product { Id = 6, CategoryId = 4, NameEn = "Cooking Oil 2L", NameAr = "زيت طهي 2 لتر", Price = 6.50m, StockQuantity = 14, SKU = "GRC002" },
            new Product { Id = 23, CategoryId = 4, NameEn = "Sugar 2kg", NameAr = "سكر 2 كيلو", Price = 3.50m, StockQuantity = 25, SKU = "GRC003" },
            new Product { Id = 24, CategoryId = 4, NameEn = "Rice 5kg", NameAr = "أرز 5 كيلو", Price = 9.00m, StockQuantity = 10, SKU = "GRC004" },
            new Product { Id = 25, CategoryId = 4, NameEn = "Pasta 500g", NameAr = "مكرونة 500 جرام", Price = 1.50m, StockQuantity = 40, SKU = "GRC005" },
            new Product { Id = 26, CategoryId = 4, NameEn = "Tomato Paste", NameAr = "معجون طماطم", Price = 0.80m, StockQuantity = 50, SKU = "GRC006" },
            new Product { Id = 27, CategoryId = 4, NameEn = "Salt 1kg", NameAr = "ملح 1 كيلو", Price = 0.50m, StockQuantity = 100, SKU = "GRC007" },
            new Product { Id = 28, CategoryId = 4, NameEn = "Lentils 1kg", NameAr = "عدس 1 كيلو", Price = 4.00m, StockQuantity = 20, SKU = "GRC008" },
            new Product { Id = 29, CategoryId = 4, NameEn = "Flour 2kg", NameAr = "دقيق 2 كيلو", Price = 3.00m, StockQuantity = 30, SKU = "GRC009" },
            new Product { Id = 30, CategoryId = 4, NameEn = "Tea Bags 100s", NameAr = "شاي 100 فتلة", Price = 4.50m, StockQuantity = 15, SKU = "GRC010" },

            // General (Category 1)
            new Product { Id = 35, CategoryId = 1, NameEn = "Bar Soap", NameAr = "صابون", Price = 1.20m, StockQuantity = 47, SKU = "GEN001" },
            new Product { Id = 36, CategoryId = 1, NameEn = "Toothpaste", NameAr = "معجون أسنان", Price = 3.00m, StockQuantity = 20, SKU = "GEN002" },
            new Product { Id = 37, CategoryId = 1, NameEn = "Shampoo", NameAr = "شامبو", Price = 5.50m, StockQuantity = 15, SKU = "GEN003" },
            new Product { Id = 38, CategoryId = 1, NameEn = "Detergent 1kg", NameAr = "منظف غسيل 1 كيلو", Price = 6.00m, StockQuantity = 10, SKU = "GEN004" },
            new Product { Id = 39, CategoryId = 1, NameEn = "Toilet Paper 4pk", NameAr = "ورق تواليت 4 رول", Price = 2.50m, StockQuantity = 30, SKU = "GEN005" },
            new Product { Id = 40, CategoryId = 1, NameEn = "Sponge", NameAr = "إسفنج", Price = 1.00m, StockQuantity = 50, SKU = "GEN006" },
            new Product { Id = 41, CategoryId = 1, NameEn = "Battery AA 4pk", NameAr = "بطاريات AA 4 حبات", Price = 4.00m, StockQuantity = 12, SKU = "GEN007" },
            new Product { Id = 42, CategoryId = 1, NameEn = "Matches Box", NameAr = "علبة كبريت", Price = 0.50m, StockQuantity = 100, SKU = "GEN008" },
            new Product { Id = 43, CategoryId = 1, NameEn = "Candle Pack", NameAr = "باكت شموع", Price = 3.00m, StockQuantity = 10, SKU = "GEN009" },
            new Product { Id = 44, CategoryId = 1, NameEn = "Trash Bags", NameAr = "أكياس نفايات", Price = 2.00m, StockQuantity = 25, SKU = "GEN010" }
        );
    }
}
