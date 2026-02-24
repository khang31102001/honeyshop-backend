using HoneyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoneyShop.Infrastructure.Persistence
{
    public class HoneyShopDbContext : DbContext
    {
        public HoneyShopDbContext(DbContextOptions<HoneyShopDbContext> options) :base (options) { }

        public DbSet<User> Users => Set<User>();

        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply config (Fluent)
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(HoneyShopDbContext).Assembly);
        }

    }
}
