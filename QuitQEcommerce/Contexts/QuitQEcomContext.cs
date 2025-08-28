using Microsoft.EntityFrameworkCore;
using QuitQEcommerce.Models;

namespace QuitQEcommerce.Contexts
{
    public class QuitQEcomContext : DbContext
    {
        public QuitQEcomContext(DbContextOptions options) : base(options)
        {
        }

        // DbSets for all your tables
        public DbSet<StatusMaster> StatusMasters { get; set; } = null!;
        public DbSet<PeopleStatusMaster> PeopleStatusMasters { get; set; } = null!;
        public DbSet<ProductStatusMaster> ProductStatusMasters { get; set; } = null!;
        public DbSet<OrderStatusMaster> OrderStatusMasters { get; set; } = null!;
        public DbSet<CountryMaster> CountryMasters { get; set; } = null!;
        public DbSet<StateMaster> StateMasters { get; set; } = null!;
        public DbSet<CityMaster> CityMasters { get; set; } = null!;
        public DbSet<Address> Addresses { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!; // Main User entity
        public DbSet<AuthUser> AuthUsers { get; set; } = null!; // For authentication
        public DbSet<Seller> Sellers { get; set; } = null!;
        public DbSet<CategoryMaster> CategoryMasters { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<ProductImages> ProductImages { get; set; } = null!;
        public DbSet<Cart> Carts { get; set; } = null!;
        public DbSet<CartDetails> CartDetails { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderDetails> OrderDetails { get; set; } = null!;

        // --- NEW DbSets for Role Management ---
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<UserRole> UserRoles { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships and constraints for existing entities

            // StatusMaster relationships
            modelBuilder.Entity<PeopleStatusMaster>()
                .HasOne(ps => ps.StatusMaster)
                .WithMany()
                .HasForeignKey(ps => ps.Status)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductStatusMaster>()
                .HasOne(prs => prs.StatusMaster)
                .WithMany()
                .HasForeignKey(prs => prs.Status)
                .OnDelete(DeleteBehavior.Restrict);

            // Removed the incorrect relationship configuration for OrderStatusMaster
            // modelBuilder.Entity<OrderStatusMaster>()
            //     .HasOne(os => os.StatusMaster)
            //     .WithMany()
            //     .HasForeignKey(os => os.Status)
            //     .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CountryMaster>()
                .HasOne(c => c.StatusMaster)
                .WithMany()
                .HasForeignKey(c => c.Status)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StateMaster>()
                .HasOne(s => s.StatusMaster)
                .WithMany()
                .HasForeignKey(s => s.Status)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CityMaster>()
                .HasOne(c => c.StatusMaster)
                .WithMany()
                .HasForeignKey(c => c.Status)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Address>()
                .HasOne(a => a.StatusMaster)
                .WithMany()
                .HasForeignKey(a => a.Status)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CategoryMaster>()
                .HasOne(cm => cm.StatusMaster)
                .WithMany()
                .HasForeignKey(cm => cm.Status)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductImages>()
                .HasOne(pi => pi.StatusMaster)
                .WithMany()
                .HasForeignKey(pi => pi.Status)
                .OnDelete(DeleteBehavior.Restrict);


            // Location relationships
            modelBuilder.Entity<StateMaster>()
                .HasOne(s => s.CountryMaster)
                .WithMany(c => c.States)
                .HasForeignKey(s => s.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CityMaster>()
                .HasOne(c => c.StateMaster)
                .WithMany(s => s.Cities)
                .HasForeignKey(c => c.StateId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Address>()
                .HasOne(a => a.CityMaster)
                .WithMany(c => c.Addresses)
                .HasForeignKey(a => a.CityId)
                .OnDelete(DeleteBehavior.Restrict);


            // User and Seller relationships
            modelBuilder.Entity<User>()
                .HasKey(u => u.UserId); // Explicitly define UserId as Primary Key for User

            modelBuilder.Entity<User>()
                .HasOne(u => u.Address)
                .WithMany(a => a.Users) // Assuming Address can have multiple Users
                .HasForeignKey(u => u.AddressId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasOne(u => u.PeopleStatusMaster)
                .WithMany() // Assuming PeopleStatusMaster can be linked to many Users
                .HasForeignKey(u => u.UserStatus)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Seller>()
                .HasOne(s => s.Address)
                .WithMany(a => a.Sellers) // Assuming Address can have multiple Sellers
                .HasForeignKey(s => s.AddressId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Seller>()
                .HasOne(s => s.PeopleStatusMaster)
                .WithMany() // Assuming PeopleStatusMaster can be linked to many Sellers
                .HasForeignKey(s => s.SellerStatus)
                .OnDelete(DeleteBehavior.Restrict);

            // AuthUser configuration (Username as PK)
            modelBuilder.Entity<AuthUser>()
                .HasKey(au => au.Username);

            // Product relationships
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Seller)
                .WithMany(s => s.Products)
                .HasForeignKey(p => p.SellerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.CategoryMaster)
                .WithMany(cm => cm.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.ProductStatusMaster)
                .WithMany()
                .HasForeignKey(p => p.ProductStatus)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductImages>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.ProductImages)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Cart relationships
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithMany(u => u.Carts)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Cart>()
                .HasIndex(c => new { c.UserId, c.ProductId })
                .IsUnique();

            modelBuilder.Entity<Cart>()
                .HasOne(c => c.Product)
                .WithMany(p => p.Carts)
                .HasForeignKey(c => c.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // CartDetails relationships
            modelBuilder.Entity<CartDetails>()
                .HasOne(cd => cd.Cart)
                .WithMany(c => c.CartDetails)
                .HasForeignKey(cd => cd.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartDetails>()
                .HasOne(cd => cd.Product)
                .WithMany(p => p.CartDetails)
                .HasForeignKey(cd => cd.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CartDetails>()
                .HasIndex(cd => new { cd.CartId, cd.ProductId })
                .IsUnique();

            // Order relationships
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.ShippingAddress)
                .WithMany(a => a.Orders)
                .HasForeignKey(o => o.ShippingAddressId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.OrderStatusMaster)
                .WithMany()
                .HasForeignKey(o => o.OrderStatus)
                .OnDelete(DeleteBehavior.Restrict);

            // OrderDetails relationships
            modelBuilder.Entity<OrderDetails>()
                .HasOne(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderDetails>()
                .HasOne(od => od.Product)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(od => od.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderDetails>()
                .HasIndex(od => new { od.OrderId, od.ProductId })
                .IsUnique();


            // --- NEW Role Management Configurations ---
            // Configure the many-to-many relationship for UserRoles
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId }); // Composite primary key using UserId

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId); // Foreign key to User's primary key (UserId)

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId);

            // --- Seed Data for Roles (NEW) ---
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "Seller" },
                new Role { RoleId = 3, RoleName = "Buyer" }
            );


            // Seed Data for existing Status Masters
            modelBuilder.Entity<StatusMaster>().HasData(
                new StatusMaster { StatusId = 1, StatusName = "Active" },
                new StatusMaster { StatusId = 2, StatusName = "Inactive" },
                new StatusMaster { StatusId = 3, StatusName = "Pending" },
                new StatusMaster { StatusId = 4, StatusName = "Blocked" }
            );

            modelBuilder.Entity<PeopleStatusMaster>().HasData(
                new PeopleStatusMaster { StatusId = 1, StatusName = "Active User", Status = 1 },
                new PeopleStatusMaster { StatusId = 2, StatusName = "Inactive User", Status = 2 },
                new PeopleStatusMaster { StatusId = 3, StatusName = "Active Seller", Status = 1 },
                new PeopleStatusMaster { StatusId = 4, StatusName = "Inactive Seller", Status = 2 },
                new PeopleStatusMaster { StatusId = 5, StatusName = "New User Pending Approval", Status = 3 },
                new PeopleStatusMaster { StatusId = 6, StatusName = "New Seller Pending Approval", Status = 3 }
            );

            modelBuilder.Entity<ProductStatusMaster>().HasData(
                new ProductStatusMaster { StatusId = 1, StatusName = "Available", Status = 1 },
                new ProductStatusMaster { StatusId = 2, StatusName = "Out of Stock", Status = 2 },
                new ProductStatusMaster { StatusId = 3, StatusName = "Discontinued", Status = 2 }
            );

            // Corrected Seed Data for OrderStatusMaster (removed the redundant 'Status' property)
            modelBuilder.Entity<OrderStatusMaster>().HasData(
                new OrderStatusMaster { StatusId = 1, StatusName = "Pending" },
                new OrderStatusMaster { StatusId = 2, StatusName = "Processing" },
                new OrderStatusMaster { StatusId = 3, StatusName = "Shipped" },
                new OrderStatusMaster { StatusId = 4, StatusName = "Delivered" },
                new OrderStatusMaster { StatusId = 5, StatusName = "Cancelled" },
                new OrderStatusMaster { StatusId = 6, StatusName = "Returned" }
            );

            // Important: Call the base method to ensure inherited configurations are applied
            base.OnModelCreating(modelBuilder);
        }
    }
}