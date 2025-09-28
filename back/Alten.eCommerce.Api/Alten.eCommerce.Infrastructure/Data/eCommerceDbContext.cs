using Alten.eCommerce.Core.Entities;
using Alten.eCommerce.Core.Token;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Hosting;
using System;
using System.Reflection.Emit;

namespace Alten.eCommerce.Infrastructure.Data
{
    public class eCommerceDbContext(DbContextOptions<eCommerceDbContext> options) : DbContext(options)
    {
        private IDbContextTransaction Transaction { get; set; }

        public eCommerceDbContext BeginTransaction()
        {
            Transaction = this.Database.BeginTransaction();
            return this;
        }

        public bool EndTransaction()
        {
            try
            {
                this.SaveChanges();
                Transaction.Commit();
            }
            catch (Exception dbEx)
            {
                // add your exception handling code here
            }
            return true;
        }
        
        public void RollBack()
        {
            Transaction.Rollback();
            Dispose();
        }

        public DbSet<UserEntity> Users { get; set; }
        public DbSet<BasketEntity> Baskets { get; set; }
        public DbSet<ProductEntity> Products { get; set; }
        public DbSet<OrderEntity> Orders { get; set; }
        public DbSet<WishEntity> Wishes { get; set; }
        public DbSet<ContactEntity> Contacts { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            _ = builder.Entity<UserEntity>().HasData([
                 new UserEntity
                 {
                     Id = Guid.NewGuid().ToString(),
                     FirstName = "Admin",
                     UserName = "admin",
                     Email = "admin@admin.com",
                     Password = PasswordHashHandler.HashPassword("Admin@123")
                 }
                ]);

            builder.Entity<WishEntity>()
                .HasOne(w => w.User)
                .WithMany()
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
