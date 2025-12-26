# API Development Plan

**Project:** POC Driver Test GaussDB - REST API  
**Phase:** Post Sprint 1 & 2  
**Timeline:** 2-3 weeks after Sprint 2 completion

---

## 🎯 Objective

Develop a production-ready REST API using the validated GaussDB .NET driver (Gaussgsql.dll) to demonstrate real-world application integration.

---

## 📋 Prerequisites

### Must Complete First:
- ✅ Sprint 1 (ABDN) - Core functionality validated
- ⏳ Sprint 2 (EFGHIJKL) - Advanced features validated
- ✅ Security implementation (environment variables)
- ✅ Database connectivity confirmed

### Required Knowledge:
- GaussDB driver capabilities and limitations
- Performance characteristics from Sprint 2 tests
- Best practices identified during testing

---

## 🏗️ Architecture

### Project Structure

```
poc-drivertest-gausdb/
├── src/
│   ├── PocDriverNet.Core/              # Existing - Entities & Interfaces
│   ├── PocDriverNet.Infrastructure/    # Existing - Data Access
│   └── PocDriverNet.API/               # NEW - REST API
│       ├── Controllers/
│       │   ├── ProductsController.cs
│       │   ├── CategoriesController.cs
│       │   ├── WarehousesController.cs
│       │   ├── CustomersController.cs
│       │   ├── EmployeesController.cs
│       │   └── HealthController.cs
│       ├── DTOs/
│       │   ├── Requests/
│       │   │   ├── CreateProductRequest.cs
│       │   │   ├── UpdateProductRequest.cs
│       │   │   └── BulkProductRequest.cs
│       │   └── Responses/
│       │       ├── ProductResponse.cs
│       │       ├── ApiResponse.cs
│       │       └── PagedResponse.cs
│       ├── Services/
│       │   ├── IProductService.cs
│       │   ├── ProductService.cs
│       │   ├── ICategoryService.cs
│       │   └── CategoryService.cs
│       ├── Middleware/
│       │   ├── ErrorHandlingMiddleware.cs
│       │   ├── RequestLoggingMiddleware.cs
│       │   └── PerformanceMonitoringMiddleware.cs
│       ├── Filters/
│       │   ├── ValidationFilter.cs
│       │   └── ExceptionFilter.cs
│       ├── Extensions/
│       │   ├── ServiceCollectionExtensions.cs
│       │   └── ApplicationBuilderExtensions.cs
│       ├── Program.cs
│       ├── appsettings.json
│       └── appsettings.Development.json
└── tests/
    └── PocDriverNet.API.Tests/         # NEW - API Tests
        ├── Integration/
        ├── Unit/
        └── Load/
```

---

## 🔌 API Endpoints

### Phase 1: Sprint 1 Endpoints (ABDN)

#### Products API

```http
# List products with pagination
GET /api/v1/products?page=1&pageSize=20&sortBy=name&order=asc
Response: 200 OK
{
  "data": [...],
  "page": 1,
  "pageSize": 20,
  "totalCount": 150,
  "totalPages": 8
}

# Get product by ID
GET /api/v1/products/{id}
Response: 200 OK / 404 Not Found

# Create product
POST /api/v1/products
Request Body:
{
  "productCode": "PROD-001",
  "productName": "Test Product",
  "description": "Description",
  "unitPrice": 100.00,
  "costPrice": 70.00,
  "categoryId": 1
}
Response: 201 Created

# Update product
PUT /api/v1/products/{id}
Request Body: { ... }
Response: 200 OK / 404 Not Found

# Delete product
DELETE /api/v1/products/{id}
Response: 204 No Content / 404 Not Found

# Search products
GET /api/v1/products/search?q=laptop&minPrice=500&maxPrice=2000
Response: 200 OK
```

#### Categories API

```http
GET /api/v1/categories
GET /api/v1/categories/{id}
POST /api/v1/categories
PUT /api/v1/categories/{id}
DELETE /api/v1/categories/{id}
```

#### Health & Monitoring

```http
# Health check
GET /api/health
Response: 200 OK
{
  "status": "Healthy",
  "database": "Connected",
  "timestamp": "2025-12-16T10:00:00Z"
}

# API version
GET /api/version
Response: 200 OK
{
  "version": "1.0.0",
  "apiName": "PocDriverNet API",
  "driver": "Gaussgsql v1.0.0"
}
```

### Phase 2: Sprint 2 Endpoints (EFGHIJKL)

#### Bulk Operations

```http
# Bulk insert products
POST /api/v1/products/bulk
Request Body:
{
  "products": [
    { "productCode": "...", "productName": "...", ... },
    { "productCode": "...", "productName": "...", ... }
  ]
}
Response: 201 Created
{
  "inserted": 100,
  "failed": 0,
  "duration": "1.2s"
}

# Bulk update products
PUT /api/v1/products/bulk
Response: 200 OK

# Bulk delete products
DELETE /api/v1/products/bulk
Request Body: { "ids": [1, 2, 3, ...] }
Response: 200 OK
```

#### Advanced Queries

```http
# Get products with statistics
GET /api/v1/products/statistics
Response: 200 OK
{
  "totalProducts": 1500,
  "averagePrice": 250.00,
  "totalValue": 375000.00,
  "byCategory": [...]
}

# Complex search with joins
GET /api/v1/products/advanced-search
Query params: category, warehouse, priceRange, inStock, etc.
Response: 200 OK
```

#### Stored Procedures

```http
# Execute stored procedure
POST /api/v1/procedures/get_low_stock_products
Request Body:
{
  "parameters": {
    "threshold": 10
  }
}
Response: 200 OK
```

#### Performance Metrics

```http
# Get performance metrics
GET /api/v1/metrics/performance
Response: 200 OK
{
  "averageResponseTime": "45ms",
  "requestsPerSecond": 150,
  "activeConnections": 25,
  "cacheHitRate": "85%"
}
```

---

## 🛠️ Technology Stack

### Core Framework
- **ASP.NET Core 8.0** - Web API framework
- **C# 12** - Programming language

### Data Access
- **Gaussgsql.dll** - GaussDB driver (validated)
- **Dapper** - Micro-ORM for queries
- **Entity Framework Core 8** - For complex operations

### API Features
- **Swagger/OpenAPI** - API documentation
- **FluentValidation** - Request validation
- **AutoMapper** - DTO mapping
- **Serilog** - Structured logging

### Optional Enhancements
- **JWT Bearer** - Authentication
- **Redis** - Caching
- **MediatR** - CQRS pattern
- **Polly** - Resilience policies

---

## 📦 NuGet Packages

```xml
<ItemGroup>
  <!-- Core -->
  <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="8.0.0" />
  <PackageReference Include="Swashbuckle.AspNetCore" Version="6.5.0" />
  
  <!-- Data Access -->
  <PackageReference Include="Dapper" Version="2.1.35" />
  <PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
  
  <!-- Validation & Mapping -->
  <PackageReference Include="FluentValidation.AspNetCore" Version="11.3.0" />
  <PackageReference Include="AutoMapper.Extensions.Microsoft.DependencyInjection" Version="12.0.1" />
  
  <!-- Logging -->
  <PackageReference Include="Serilog.AspNetCore" Version="8.0.0" />
  <PackageReference Include="Serilog.Sinks.Console" Version="5.0.1" />
  <PackageReference Include="Serilog.Sinks.File" Version="5.0.0" />
  
  <!-- Environment -->
  <PackageReference Include="DotNetEnv" Version="3.1.1" />
  
  <!-- Optional -->
  <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.0" />
  <PackageReference Include="StackExchange.Redis" Version="2.7.10" />
</ItemGroup>
```

---

## 🔧 Implementation Steps

### Week 1: Project Setup & Basic CRUD

**Day 1-2: Project Initialization**
```bash
# Create API project
dotnet new webapi -n PocDriverNet.API -o src/PocDriverNet.API

# Add project references
cd src/PocDriverNet.API
dotnet add reference ../PocDriverNet.Core
dotnet add reference ../PocDriverNet.Infrastructure

# Install packages
dotnet add package Swashbuckle.AspNetCore
dotnet add package Serilog.AspNetCore
dotnet add package FluentValidation.AspNetCore
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection
dotnet add package DotNetEnv
```

**Day 3-4: Configure Services**
- Setup dependency injection
- Configure database connection from .env
- Setup Swagger
- Configure logging
- Add CORS policy

**Day 5-7: Implement Products CRUD**
- Create ProductsController
- Implement GET, POST, PUT, DELETE
- Add DTOs and validation
- Add error handling middleware
- Write unit tests

### Week 2: Advanced Features

**Day 8-10: Additional Controllers**
- CategoriesController
- WarehousesController
- CustomersController
- EmployeesController

**Day 11-12: Pagination & Filtering**
- Implement pagination
- Add sorting
- Add filtering
- Search functionality

**Day 13-14: Testing & Documentation**
- Integration tests
- API documentation
- Postman collection
- Performance testing

### Week 3: Sprint 2 Features & Polish

**Day 15-17: Bulk Operations**
- Bulk insert endpoint
- Bulk update endpoint
- Bulk delete endpoint
- Performance optimization

**Day 18-19: Advanced Features**
- Stored procedures endpoint
- Statistics endpoint
- Performance metrics
- Caching implementation

**Day 20-21: Final Polish**
- Security hardening
- Load testing
- Documentation finalization
- Deployment preparation

---

## 📝 Code Examples

### Program.cs

```csharp
using DotNetEnv;
using PocDriverNet.API.Extensions;
using Serilog;

// Load environment variables
Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Custom service registration
builder.Services.AddDatabaseServices();
builder.Services.AddApplicationServices();
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddFluentValidation();

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseErrorHandling();
app.UseRequestLogging();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

### ProductsController.cs

```csharp
[ApiController]
[Route("api/v1/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IProductService productService,
        ILogger<ProductsController> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<ProductResponse>), 200)]
    public async Task<IActionResult> GetProducts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? sortBy = "name",
        [FromQuery] string? order = "asc")
    {
        var result = await _productService.GetProductsAsync(
            page, pageSize, sortBy, order);
        
        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductResponse), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetProduct(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        
        if (product == null)
            return NotFound(new { message = $"Product {id} not found" });
        
        return Ok(product);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProductResponse), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> CreateProduct(
        [FromBody] CreateProductRequest request)
    {
        var product = await _productService.CreateProductAsync(request);
        
        return CreatedAtAction(
            nameof(GetProduct),
            new { id = product.Id },
            product);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ProductResponse), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> UpdateProduct(
        int id,
        [FromBody] UpdateProductRequest request)
    {
        var product = await _productService.UpdateProductAsync(id, request);
        
        if (product == null)
            return NotFound(new { message = $"Product {id} not found" });
        
        return Ok(product);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var deleted = await _productService.DeleteProductAsync(id);
        
        if (!deleted)
            return NotFound(new { message = $"Product {id} not found" });
        
        return NoContent();
    }
}
```

### ErrorHandlingMiddleware.cs

```csharp
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(
        RequestDelegate next,
        ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = exception switch
        {
            ArgumentException => StatusCodes.Status400BadRequest,
            KeyNotFoundException => StatusCodes.Status404NotFound,
            UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status500InternalServerError
        };

        var response = new
        {
            error = exception.Message,
            statusCode = context.Response.StatusCode,
            timestamp = DateTime.UtcNow
        };

        return context.Response.WriteAsJsonAsync(response);
    }
}
```

---

## 🧪 Testing Strategy

### Unit Tests
```csharp
public class ProductsControllerTests
{
    [Fact]
    public async Task GetProduct_ExistingId_ReturnsProduct()
    {
        // Arrange
        var mockService = new Mock<IProductService>();
        var controller = new ProductsController(mockService.Object, Mock.Of<ILogger<ProductsController>>());
        
        // Act
        var result = await controller.GetProduct(1);
        
        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }
}
```

### Integration Tests
```csharp
public class ProductsApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProductsApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetProducts_ReturnsSuccessStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/products");
        
        // Assert
        response.EnsureSuccessStatusCode();
    }
}
```

---

## 📊 Success Criteria

### Performance
- [ ] Average response time < 200ms
- [ ] Support 100+ concurrent requests
- [ ] 99.9% uptime
- [ ] Database connection pooling optimized

### Quality
- [ ] 80%+ code coverage
- [ ] All endpoints documented in Swagger
- [ ] Input validation on all endpoints
- [ ] Proper error handling

### Security
- [ ] No credentials in code
- [ ] Environment-based configuration
- [ ] HTTPS enforced
- [ ] CORS properly configured
- [ ] SQL injection prevention

### Documentation
- [ ] Swagger UI complete
- [ ] README with setup instructions
- [ ] Postman collection
- [ ] API usage examples

---

## 🚀 Deployment

### Development
```bash
dotnet run --project src/PocDriverNet.API
# API available at https://localhost:5001
```

### Production Considerations
- Use production .env configuration
- Enable HTTPS
- Configure logging to file/external service
- Setup health checks
- Configure rate limiting
- Enable response caching
- Setup monitoring (Application Insights, etc.)

---

## 📚 Resources

- ASP.NET Core Documentation: https://docs.microsoft.com/aspnet/core
- Swagger/OpenAPI: https://swagger.io/
- Dapper: https://github.com/DapperLib/Dapper
- Serilog: https://serilog.net/

---

**Next Steps:**
1. Complete Sprint 2 testing
2. Review performance benchmarks
3. Finalize API requirements
4. Begin API development

**Status:** Ready to start after Sprint 2 completion
