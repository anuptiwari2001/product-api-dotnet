using Mango.Services.ShoppingCartApi.Models;
using Microsoft.EntityFrameworkCore;
using CartProduct = Mango.Services.ShoppingCartApi.Models.ProductDto;

namespace Mango.Services.ShppingCartApi.DbContexts
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<CartHeaderDto> CartHeaders => Set<CartHeaderDto>();
        public DbSet<CartDetailsDto> CartDetails => Set<CartDetailsDto>();
        public DbSet<CartProduct> Products => Set<CartProduct>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CartHeaderDto>(entity =>
            {
                entity.HasKey(cart => cart.CartHeaderId);
                entity.Property(cart => cart.UserId).IsRequired();
                entity.Property(cart => cart.CouponCode).HasMaxLength(50);
                entity.Property(cart => cart.CartTotal).HasPrecision(18, 2);
                entity.Property(cart => cart.Discount).HasPrecision(18, 2);
            });

            modelBuilder.Entity<CartDetailsDto>(entity =>
            {
                entity.HasKey(cartItem => cartItem.CartDetailsId);
                entity.HasOne(cartItem => cartItem.CartHeader)
                    .WithMany(cart => cart.CartDetails)
                    .HasForeignKey(cartItem => cartItem.CartHeaderId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(cartItem => cartItem.Product)
                    .WithMany()
                    .HasForeignKey(cartItem => cartItem.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}