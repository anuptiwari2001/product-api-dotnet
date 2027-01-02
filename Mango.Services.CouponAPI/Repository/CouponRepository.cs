using Mango.Services.CouponAPI.DbContexts;
using Mango.Services.CouponAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace Mango.Services.CouponAPI.Repository
{
    public class CouponRepository : ICouponRepository
    {
        private readonly CouponDbContext _context;

        public CouponRepository(CouponDbContext context)
        {
            _context = context;
        }

        public async Task<Coupon?> GetCouponByCode(string couponCode)
        {
            return await _context.Coupons
                .FirstOrDefaultAsync(c => c.CouponCode == couponCode);
        }

        public async Task<IEnumerable<Coupon>> GetAllCoupons()
        {
            return await _context.Coupons.ToListAsync();
        }

        public async Task<Coupon> CreateCoupon(Coupon coupon)
        {
            _context.Coupons.Add(coupon);
            await _context.SaveChangesAsync();
            return coupon;
        }

        public async Task<bool> UpdateCoupon(Coupon coupon)
        {
            _context.Coupons.Update(coupon);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteCoupon(int couponId)
        {
            var coupon = await _context.Coupons.FindAsync(couponId);
            if (coupon == null)
                return false;

            _context.Coupons.Remove(coupon);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
