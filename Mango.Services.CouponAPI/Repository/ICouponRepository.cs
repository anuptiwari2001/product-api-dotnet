using Mango.Services.CouponAPI.Models;

namespace Mango.Services.CouponAPI.Repository
{
    public interface ICouponRepository
    {
        Task<Coupon?> GetCouponByCode(string couponCode);
        Task<IEnumerable<Coupon>> GetAllCoupons();
        Task<Coupon> CreateCoupon(Coupon coupon);
        Task<bool> UpdateCoupon(Coupon coupon);
        Task<bool> DeleteCoupon(int couponId);
    }
}
