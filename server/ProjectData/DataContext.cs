using API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace API.ProjectData
{
    public class DataContext: IdentityDbContext<AppUser>
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }
        public DbSet<product> product { get; set; }
        public DbSet<mcategory> mcategory { get; set; }

        public DbSet<mcutrack> mcutrack { get; set; }

        public DbSet<MUser> MUser { get; set; } 

        public DbSet<Utype> Utypes { get; set; }

        public  DbSet<UserRole> UserRole { get; set; }

        public DbSet<ShoppingCart> ShoppingCart { get; set; }

        public DbSet<CartItem> CartItems { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; } 

    }
}
