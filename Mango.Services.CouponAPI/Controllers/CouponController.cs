using AutoMapper;
using Mango.Services.CouponAPI.Models;
using Mango.Services.CouponAPI.Models.Dto;
using Mango.Services.CouponAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Mango.Services.CouponAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CouponController : ControllerBase
    {
        private readonly ICouponRepository _couponRepository;
        private readonly IMapper _mapper;

        public CouponController(ICouponRepository couponRepository, IMapper mapper)
        {
            _couponRepository = couponRepository;
            _mapper = mapper;
        }

        [HttpGet("GetByCode/{code}")]
        public async Task<ActionResult<ResponseDto>> GetByCode(string code)
        {
            try
            {
                var coupon = await _couponRepository.GetCouponByCode(code);
                if (coupon is null)
                {
                    return NotFound(new ResponseDto
                    {
                        IsSuccess = false,
                        ErrorMessages = new List<string> { "Coupon not found" }
                    });
                }

                return Ok(new ResponseDto { Result = _mapper.Map<CouponDto>(coupon) });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ResponseDto
                {
                    IsSuccess = false,
                    ErrorMessages = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<ResponseDto>> GetAll()
        {
            try
            {
                var coupons = await _couponRepository.GetAllCoupons();
                return Ok(new ResponseDto { Result = _mapper.Map<List<CouponDto>>(coupons) });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ResponseDto
                {
                    IsSuccess = false,
                    ErrorMessages = new List<string> { ex.Message }
                });
            }
        }

        [HttpPost("Create")]
        public async Task<ActionResult<ResponseDto>> Create([FromBody] CouponDto couponDto)
        {
            try
            {
                var coupon = _mapper.Map<Coupon>(couponDto);
                var createdCoupon = await _couponRepository.CreateCoupon(coupon);
                return Ok(new ResponseDto
                {
                    Result = _mapper.Map<CouponDto>(createdCoupon),
                    DisplayMessage = "Coupon created successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ResponseDto
                {
                    IsSuccess = false,
                    ErrorMessages = new List<string> { ex.Message }
                });
            }
        }

        [HttpPut("Update")]
        public async Task<ActionResult<ResponseDto>> Update([FromBody] CouponDto couponDto)
        {
            try
            {
                var coupon = _mapper.Map<Coupon>(couponDto);
                var success = await _couponRepository.UpdateCoupon(coupon);
                if (!success)
                {
                    return NotFound(new ResponseDto
                    {
                        IsSuccess = false,
                        DisplayMessage = "Coupon not found"
                    });
                }

                return Ok(new ResponseDto { DisplayMessage = "Coupon updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ResponseDto
                {
                    IsSuccess = false,
                    ErrorMessages = new List<string> { ex.Message }
                });
            }
        }

        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult<ResponseDto>> Delete(int id)
        {
            try
            {
                var success = await _couponRepository.DeleteCoupon(id);
                if (!success)
                {
                    return NotFound(new ResponseDto
                    {
                        IsSuccess = false,
                        DisplayMessage = "Coupon not found"
                    });
                }

                return Ok(new ResponseDto { DisplayMessage = "Coupon deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ResponseDto
                {
                    IsSuccess = false,
                    ErrorMessages = new List<string> { ex.Message }
                });
            }
        }
    }
}
