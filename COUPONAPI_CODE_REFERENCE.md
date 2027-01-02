# Mango.Services.CouponAPI - Code Reference Guide

## 1. Coupon Model (Cart.cs → Coupon)
**Location**: `Mango.Services.CouponAPI\Cart.cs`
```csharp
namespace Mango.Services.CouponAPI.Models
{
	public class Coupon
	{
		public int CouponId { get; set; }
		public string CouponCode { get; set; } = string.Empty;
		public double DiscountAmount { get; set; }
		public int MinAmount { get; set; }
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}
}
```

## 2. CouponDto (CartHeaderDto.cs → CouponDto)
**Location**: `Mango.Services.CouponAPI\Models\Dto\CartHeaderDto.cs`
```csharp
namespace Mango.Services.CouponAPI.Models.Dto
{
	public class CouponDto
	{
		public int CouponId { get; set; }
		public string CouponCode { get; set; } = string.Empty;
		public double DiscountAmount { get; set; }
		public int MinAmount { get; set; }
		public DateTime CreatedAt { get; set; }
	}
}
```

## 3. ResponseDto
**Location**: `Mango.Services.CouponAPI\Models\Dto\ResponseDto.cs`
```csharp
namespace Mango.Services.CouponAPI.Models.Dto
{
	public class ResponseDto
	{
		public bool IsSuccess { get; set; } = true;
		public object? Result { get; set; }
		public string DisplayMessage { get; set; } = string.Empty;
		public List<string> ErrorMessages { get; set; } = new List<string>();
	}
}
```

## 4. ApplicationDbContext
**Location**: `Mango.Services.CouponAPI\DbContexts\ApplicationDbContext.cs`
```csharp
using Mango.Services.CouponAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace Mango.Services.CouponAPI.DbContexts
{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
			: base(options) { }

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
```

## 5. ICouponRepository
**Location**: `Mango.Services.CouponAPI\Repository\ICouponRepository.cs`
```csharp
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
```

## 6. CouponRepository
**Location**: `Mango.Services.CouponAPI\Repository\CouponRepository.cs`
```csharp
using Mango.Services.CouponAPI.DbContexts;
using Mango.Services.CouponAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace Mango.Services.CouponAPI.Repository
{
	public class CouponRepository : ICouponRepository
	{
		private readonly ApplicationDbContext _context;

		public CouponRepository(ApplicationDbContext context) => _context = context;

		public async Task<Coupon?> GetCouponByCode(string couponCode)
			=> await _context.Coupons
				.FirstOrDefaultAsync(c => c.CouponCode == couponCode);

		public async Task<IEnumerable<Coupon>> GetAllCoupons()
			=> await _context.Coupons.ToListAsync();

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
			if (coupon == null) return false;
			_context.Coupons.Remove(coupon);
			return await _context.SaveChangesAsync() > 0;
		}
	}
}
```

## 7. MappingConfig
**Location**: `Mango.Services.CouponAPI\MappingConfig.cs`
```csharp
using AutoMapper;
using Mango.Services.CouponAPI.Models;
using Mango.Services.CouponAPI.Models.Dto;
using Microsoft.Extensions.Logging.Abstractions;

namespace Mango.Services.CouponAPI
{
	public class MappingConfig
	{
		public static MapperConfiguration RegisterMaps()
		{
			var mappingConfig = new MapperConfiguration(config =>
			{
				config.CreateMap<Coupon, CouponDto>().ReverseMap();
			}, NullLoggerFactory.Instance);
			return mappingConfig;
		}
	}
}
```

## 8. Program.cs
**Location**: `Mango.Services.CouponAPI\Program.cs`
```csharp
using AutoMapper;
using Mango.Services.CouponAPI;
using Mango.Services.CouponAPI.DbContexts;
using Mango.Services.CouponAPI.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Services Configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IMapper>(sp => MappingConfig.RegisterMaps().CreateMapper());
builder.Services.AddScoped<ICouponRepository, CouponRepository>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

## 9. CouponController (NEW)
**Location**: `Mango.Services.CouponAPI\Controllers\CouponController.cs`
```csharp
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
		private readonly ResponseDto _responseDto;

		public CouponController(ICouponRepository couponRepository, IMapper mapper)
		{
			_couponRepository = couponRepository;
			_mapper = mapper;
			_responseDto = new ResponseDto();
		}

		[HttpGet("GetByCode/{code}")]
		public async Task<ResponseDto> GetByCode(string code)
		{
			try
			{
				var coupon = await _couponRepository.GetCouponByCode(code);
				_responseDto.Result = _mapper.Map<CouponDto>(coupon);
				return _responseDto;
			}
			catch (Exception ex)
			{
				_responseDto.IsSuccess = false;
				_responseDto.ErrorMessages = new List<string> { ex.Message };
				return _responseDto;
			}
		}

		[HttpGet("GetAll")]
		public async Task<ResponseDto> GetAll()
		{
			try
			{
				var coupons = await _couponRepository.GetAllCoupons();
				_responseDto.Result = _mapper.Map<List<CouponDto>>(coupons);
				return _responseDto;
			}
			catch (Exception ex)
			{
				_responseDto.IsSuccess = false;
				_responseDto.ErrorMessages = new List<string> { ex.Message };
				return _responseDto;
			}
		}

		[HttpPost("Create")]
		public async Task<ResponseDto> Create([FromBody] CouponDto couponDto)
		{
			try
			{
				var coupon = _mapper.Map<Coupon>(couponDto);
				var createdCoupon = await _couponRepository.CreateCoupon(coupon);
				_responseDto.Result = _mapper.Map<CouponDto>(createdCoupon);
				_responseDto.DisplayMessage = "Coupon created successfully";
				return _responseDto;
			}
			catch (Exception ex)
			{
				_responseDto.IsSuccess = false;
				_responseDto.ErrorMessages = new List<string> { ex.Message };
				return _responseDto;
			}
		}

		[HttpPut("Update")]
		public async Task<ResponseDto> Update([FromBody] CouponDto couponDto)
		{
			try
			{
				var coupon = _mapper.Map<Coupon>(couponDto);
				var success = await _couponRepository.UpdateCoupon(coupon);
				_responseDto.IsSuccess = success;
				_responseDto.DisplayMessage = success ? "Coupon updated successfully" : "Failed to update coupon";
				return _responseDto;
			}
			catch (Exception ex)
			{
				_responseDto.IsSuccess = false;
				_responseDto.ErrorMessages = new List<string> { ex.Message };
				return _responseDto;
			}
		}

		[HttpDelete("Delete/{id}")]
		public async Task<ResponseDto> Delete(int id)
		{
			try
			{
				var success = await _couponRepository.DeleteCoupon(id);
				_responseDto.IsSuccess = success;
				_responseDto.DisplayMessage = success ? "Coupon deleted successfully" : "Coupon not found";
				return _responseDto;
			}
			catch (Exception ex)
			{
				_responseDto.IsSuccess = false;
				_responseDto.ErrorMessages = new List<string> { ex.Message };
				return _responseDto;
			}
		}
	}
}
```

## 10. Configuration (appsettings.json)
**Location**: `Mango.Services.CouponAPI\appsettings.json`
```json
{
  "Logging": {
	"LogLevel": {
	  "Default": "Information",
	  "Microsoft.AspNetCore": "Warning"
	}
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
	"DefaultConnection": "Server=localhost;Database=MangoCouponAPI;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

---

## 📋 Files Status

| File | Status | Notes |
|------|--------|-------|
| Cart.cs | ✅ Modified | Now contains Coupon model |
| CartHeader.cs | ✅ Cleared | Not used in CouponAPI |
| CartDetails.cs | ✅ Cleared | Not used in CouponAPI |
| Product.cs | ✅ Cleared | Not used in CouponAPI |
| Models/Dto/CartHeaderDto.cs | ✅ Modified | Now contains CouponDto |
| Models/Dto/CartDetailsDto.cs | ✅ Cleared | Not used in CouponAPI |
| Models/Dto/CartDto.cs | ✅ Cleared | Not used in CouponAPI |
| Models/Dto/ResponseDto.cs | ✅ Fixed | Namespace corrected |
| DbContexts/ApplicationDbContext.cs | ✅ Rewritten | Coupon DbSet only |
| Repository/ICouponRepository.cs | ✅ Created | New interface |
| Repository/CouponRepository.cs | ✅ Created | New implementation |
| Controllers/CouponController.cs | ✅ Created | New controller |
| Controllers/WeatherForecastController.cs | ✅ Cleared | Not used in CouponAPI |
| MappingConfig.cs | ✅ Updated | Correct mappings |
| Program.cs | ✅ Updated | Full configuration |

