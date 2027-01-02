# 🎯 CouponAPI - Quick Reference Card

## ✅ What Was Corrected

| Aspect | Before | After |
|--------|--------|-------|
| **Models** | Cart, CartHeader, CartDetails, Product | ✅ Coupon only |
| **Model Properties** | Empty | ✅ CouponId, CouponCode, DiscountAmount, MinAmount, CreatedAt |
| **DTOs** | CartHeaderDto, CartDetailsDto, CartDto | ✅ CouponDto only |
| **DbContext** | ShoppingCartApi references + typo | ✅ CouponAPI namespace + Coupon DbSet |
| **Namespace** | ShoppingCartApi.Models.Dto | ✅ CouponAPI.Models.Dto |
| **Repository** | None | ✅ ICouponRepository + CouponRepository |
| **Controller** | WeatherForecastController | ✅ CouponController (CRUD) |
| **Mapping** | Wrong entities | ✅ Coupon ↔ CouponDto |
| **DI Configuration** | Minimal | ✅ DbContext, IMapper, Repository |
| **Build Status** | ❌ Failed | ✅ Successful |

---

## 🔗 API Endpoints

### Get Coupon by Code
```
GET /api/coupon/GetByCode/SUMMER2024
Response: { "isSuccess": true, "result": { ... }, "displayMessage": "", "errorMessages": [] }
```

### Get All Coupons
```
GET /api/coupon/GetAll
Response: { "isSuccess": true, "result": [ { ... }, { ... } ], ... }
```

### Create Coupon
```
POST /api/coupon/Create
Body: { "couponCode": "SAVE50", "discountAmount": 50, "minAmount": 100 }
Response: { "isSuccess": true, "result": { "couponId": 1, ... }, "displayMessage": "Coupon created successfully" }
```

### Update Coupon
```
PUT /api/coupon/Update
Body: { "couponId": 1, "couponCode": "SAVE50", "discountAmount": 75, "minAmount": 100 }
Response: { "isSuccess": true, "displayMessage": "Coupon updated successfully" }
```

### Delete Coupon
```
DELETE /api/coupon/Delete/1
Response: { "isSuccess": true, "displayMessage": "Coupon deleted successfully" }
```

---

## 📁 Project Structure

```
Mango.Services.CouponAPI/
├── Models/
│   ├── Coupon.cs ⭐ (was Cart.cs)
│   └── Dto/
│       ├── CouponDto.cs ⭐ (was CartHeaderDto.cs)
│       └── ResponseDto.cs
├── DbContexts/
│   └── ApplicationDbContext.cs ⭐ (completely rewritten)
├── Repository/ ⭐ (NEW)
│   ├── ICouponRepository.cs
│   └── CouponRepository.cs
├── Controllers/
│   └── CouponController.cs ⭐ (NEW)
├── Program.cs ⭐ (completely reconfigured)
├── MappingConfig.cs ⭐ (updated mappings)
└── appsettings.json (database configured)
```

---

## 🗄️ Database Table

```sql
CREATE TABLE [Coupons] (
	[CouponId] INT PRIMARY KEY IDENTITY(1,1),
	[CouponCode] NVARCHAR(50) NOT NULL UNIQUE,
	[DiscountAmount] NUMERIC(18,2) NOT NULL,
	[MinAmount] INT NOT NULL DEFAULT 0,
	[CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
```

**Connection String:**
```
Server=localhost;Database=MangoCouponAPI;Trusted_Connection=True;
MultipleActiveResultSets=true;TrustServerCertificate=True
```

---

## 🚀 Next Steps

1. **Apply Migrations**
   ```powershell
   dotnet ef migrations add InitialCreate -p "Mango.Services.CouponAPI"
   dotnet ef database update -p "Mango.Services.CouponAPI"
   ```

2. **Run & Test**
   ```powershell
   dotnet run --project "Mango.Services.CouponAPI"
   # API will be available at https://localhost:5001 or http://localhost:5000
   ```

3. **Test Endpoints** (using curl, Postman, or VS REST Client)
   ```bash
   # Create coupon
   curl -X POST https://localhost:5001/api/coupon/Create \
	 -H "Content-Type: application/json" \
	 -d '{"couponCode":"SAVE50","discountAmount":50,"minAmount":100}'

   # Get by code
   curl https://localhost:5001/api/coupon/GetByCode/SAVE50

   # Get all
   curl https://localhost:5001/api/coupon/GetAll
   ```

---

## 📊 Entity Diagram

```
┌─────────────────────────────┐
│         Coupon              │
├─────────────────────────────┤
│ CouponId (PK)               │
│ CouponCode (NVARCHAR(50))   │
│ DiscountAmount (NUMERIC)    │
│ MinAmount (INT)             │
│ CreatedAt (DATETIME2)       │
└─────────────────────────────┘
			  ↕ (AutoMapper)
┌─────────────────────────────┐
│       CouponDto             │
├─────────────────────────────┤
│ CouponId                    │
│ CouponCode                  │
│ DiscountAmount              │
│ MinAmount                   │
│ CreatedAt                   │
└─────────────────────────────┘
```

---

## 🔐 Exception Handling

All controller endpoints have try-catch blocks that return:
```json
{
  "isSuccess": false,
  "result": null,
  "displayMessage": "",
  "errorMessages": ["Error message here"]
}
```

---

## ✨ Architecture Highlights

✅ **Repository Pattern** - Data access abstraction  
✅ **Dependency Injection** - Loose coupling  
✅ **AutoMapper** - DTO mapping  
✅ **Entity Framework Core** - ORM  
✅ **Async/Await** - Non-blocking operations  
✅ **RESTful API** - Standard REST conventions  
✅ **Error Handling** - Consistent response format  

---

## 📝 Notes

- **File Names**: Cart.cs, CartHeader.cs, etc. still exist but contain corrected content
- **Old DTOs**: CartDetailsDto.cs, CartDto.cs cleared (not used)
- **Namespace**: All classes now in Mango.Services.CouponAPI (or correct sub-namespaces)
- **Build**: ✅ Successfully compiles with no errors
- **Ready**: For EF Core migrations and database setup

