using Mango.Services.CouponAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace Mango.Services.CouponAPI.DbContexts
{
    public class CouponDbContext : DbContext
    {
        public CouponDbContext(DbContextOptions<CouponDbContext> options) : base(options)
        {
        }

        public DbSet<Coupon> Coupons => Set<Coupon>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Coupon>(entity =>
            {
                entity.HasKey(c => c.CouponId);
                entity.Property(c => c.CouponCode)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(c => c.DiscountAmount)
                    .HasPrecision(18, 2);
                entity.Property(c => c.MinAmount)
                    .HasDefaultValue(0);
                entity.Property(c => c.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");
            });
        }
    }
}