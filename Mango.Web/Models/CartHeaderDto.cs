namespace Mango.Web.Models
{
    public class CartHeaderDto
    {
        public int CartHeaderId { get; set; }
        public required string UserId { get; set; }
        public string? CouponCode { get; set; }
        public decimal Discount { get; set; }
        public decimal CartTotal { get; set; }
        public ICollection<CartDetailsDto> CartDetails { get; set; } = new List<CartDetailsDto>();
    }
}
