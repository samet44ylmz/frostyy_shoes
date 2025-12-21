using GenericRepository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.WebUI.Insfracture; // Klasör ismin 'Insfracture' ise böyle kalsın
using System.Reflection;
using System.Reflection.Emit;

namespace MuratYilmaz.WebUI.Infrastructure.Context
{
    // DÜZELTME 1: Inheritance (Miras) yapısı Guid için doğru ayarlandı
    public sealed class ApplicationDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>, IUnitOfWork
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<ContactInfo> ContactInfos { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // DÜZELTME 2: Identity temel ayarları yükleniyor
            base.OnModelCreating(builder);
            builder.Entity<AppUser>().Ignore(u => u.EmailConfirmed);
            // Ayarları dışarıdan al
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

           

            builder.Entity<Product>().Property(p => p.Price).HasColumnType("decimal(18,2)");

            builder.Entity<Product>()
                 .HasOne(p => p.Category)
                 .WithMany()
                 .HasForeignKey(p => p.CategoryId)
                 .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Product>()
                .HasOne(p => p.ProductType)
                .WithMany()
                .HasForeignKey(p => p.ProductTypeId);
        }
    }
}