# ElectricityCarManagement
# Electric Car Management System

Hệ thống quản lý xe điện được xây dựng theo kiến trúc **Clean Architecture** với .NET 8.

## 🏗️ Cấu trúc dự án

```
ElectricityCarManagement/
│
├── Domain/                          # Domain Layer
│   ├── Entities/                    # Các thực thể (23 entities)
│   │   ├── User.cs
│   │   ├── Dealer.cs
│   │   ├── Vehicle.cs
│   │   ├── VehicleConfiguration.cs
│   │   ├── Customer.cs
│   │   ├── Order.cs
│   │   └── ... (và nhiều hơn)
│   │
│   └── Interfaces/                  # Repository Interfaces
│       ├── IGenericRepository.cs
│       ├── ICustomerRepository.cs
│       ├── IOrderRepository.cs
│       └── ...
│
├── Application/                     # Application Layer
│   ├── DTOs/                        # Data Transfer Objects
│   │   ├── CustomerDto.cs
│   │   ├── OrderDto.cs
│   │   ├── VehicleDto.cs
│   │   └── ...
│   │
│   └── UseCases/                    # Use Cases (Business Logic)
│       ├── Customers/
│       │   ├── CreateCustomerUseCase.cs
│       │   └── GetAllCustomersUseCase.cs
│       ├── Orders/
│       │   ├── CreateOrderUseCase.cs
│       │   └── GetOrdersByCustomerUseCase.cs
│       └── Vehicles/
│           └── GetAllVehiclesUseCase.cs
│
├── Infrastructure/                  # Infrastructure Layer
│   ├── Data/
│   │   └── ApplicationDbContext.cs  # EF Core DbContext
│   │
│   └── Repositories/                # Repository Implementations
│       ├── GenericRepository.cs
│       ├── CustomerRepository.cs
│       ├── OrderRepository.cs
│       └── ...
│
└── ElectricitycarManagement/        # API/Presentation Layer
    ├── Controllers/
    │   ├── CustomersController.cs
    │   ├── OrdersController.cs
    │   └── VehiclesController.cs
    │
    ├── Program.cs                   # Entry point + DI Configuration
    └── appsettings.json             # Configuration
```

## 📊 Database Schema

Hệ thống bao gồm 23 bảng chính:
- **USERS**: Quản lý người dùng
- **DEALERS**: Quản lý đại lý
- **VEHICLES**: Quản lý phương tiện
- **VEHICLECONFIGURATIONS**: Cấu hình xe
- **CUSTOMERS**: Quản lý khách hàng
- **ORDERS**: Quản lý đơn hàng
- **QUOTATIONS**: Báo giá
- **TESTDRIVES**: Lái thử
- **PAYMENTS**: Thanh toán
- **PROMOTIONS**: Khuyến mãi
- Và nhiều bảng khác...

## 🚀 Cách chạy dự án

### 1. Cài đặt các gói NuGet cần thiết

```bash
# Vào thư mục Infrastructure
cd Infrastructure
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools

# Vào thư mục API
cd ../ElectricitycarManagement
dotnet add package Microsoft.EntityFrameworkCore.Design
```

### 2. Cấu hình Connection String

Kiểm tra file `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ElectricityCarManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

**Lưu ý**: Bạn có thể thay đổi connection string phù hợp với SQL Server của bạn.

### 3. Tạo Migration và Update Database

```bash
# Vào thư mục API
cd ElectricitycarManagement

# Tạo migration đầu tiên
dotnet ef migrations add InitialCreate --project ../Infrastructure --startup-project .

# Update database
dotnet ef database update --project ../Infrastructure --startup-project .
```

### 4. Chạy ứng dụng

```bash
dotnet run
```

Hoặc sử dụng Visual Studio: **F5** hoặc **Ctrl + F5**

### 5. Truy cập Swagger UI

Mở trình duyệt và truy cập:
```
https://localhost:7xxx/swagger
```
hoặc
```
http://localhost:5xxx/swagger
```

## 📝 API Endpoints

### Customers
- `GET /api/customers` - Lấy danh sách tất cả khách hàng
- `POST /api/customers` - Tạo khách hàng mới

### Orders
- `POST /api/orders` - Tạo đơn hàng mới
- `GET /api/orders/customer/{customerId}` - Lấy đơn hàng theo khách hàng

### Vehicles
- `GET /api/vehicles` - Lấy danh sách tất cả xe

## 🔧 Dependency Injection

Tất cả các dependencies đã được đăng ký trong `Program.cs`:
- **DbContext**: ApplicationDbContext với SQL Server
- **Repositories**: Tất cả các repository interfaces và implementations
- **Use Cases**: Tất cả các use cases

## 🧪 Mở rộng dự án

### Thêm Entity mới
1. Tạo entity trong `Domain/Entities`
2. Thêm DbSet vào `ApplicationDbContext`
3. Tạo migration: `dotnet ef migrations add AddNewEntity`

### Thêm Use Case mới
1. Tạo DTO trong `Application/DTOs`
2. Tạo Use Case trong `Application/UseCases`
3. Đăng ký trong `Program.cs`
4. Tạo Controller trong `ElectricitycarManagement/Controllers`

### Thêm Repository mới
1. Tạo interface trong `Domain/Interfaces`
2. Implement trong `Infrastructure/Repositories`
3. Đăng ký trong `Program.cs`

## 📦 Các package cần thiết

### Infrastructure
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.*" />
```

### API
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.*" />
```

## 🎯 Clean Architecture Benefits

✅ **Tách biệt rõ ràng**: Mỗi layer có trách nhiệm riêng  
✅ **Dễ kiểm thử**: Use cases và repositories dễ dàng mock  
✅ **Dễ bảo trì**: Thay đổi infrastructure không ảnh hưởng business logic  
✅ **Độc lập framework**: Domain layer không phụ thuộc EF Core hay ASP.NET  
✅ **Dễ mở rộng**: Thêm tính năng mới mà không ảnh hưởng code cũ  

## 📖 Nguyên tắc Dependency Rule

```
Infrastructure → Application → Domain
         ↑             ↑
         └───── API ───┘
```

- **Domain** không phụ thuộc ai
- **Application** chỉ phụ thuộc Domain
- **Infrastructure** phụ thuộc Application và Domain
- **API** phụ thuộc tất cả

## 🛠️ Công nghệ sử dụng

- **.NET 8**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **SQL Server**
- **Swagger/OpenAPI**

## 📞 Liên hệ & Hỗ trợ

Nếu có vấn đề hoặc câu hỏi, vui lòng tạo issue trên GitHub repository.

---

**Happy Coding! 🚗⚡**

