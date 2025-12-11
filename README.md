# Product Order API

A production-grade RESTful API built with .NET 8 and Clean Architecture principles for managing products and orders with robust stock control and concurrency handling.

## 🎯 Overview

This API provides a complete solution for product catalog management and order processing with built-in protection against overselling, even under concurrent requests.

## ✨ Features

- **Product Management**: Full CRUD operations for products
- **Order Processing**: Place orders with multiple items
- **Stock Control**: Automatic stock reservation and deduction
- **Concurrency Protection**: Optimistic locking using RowVersion to prevent overselling
- **Transaction Management**: Atomic operations ensure data consistency
- **Input Validation**: FluentValidation for robust request validation
- **Error Handling**: Global exception middleware with proper HTTP status codes
- **API Documentation**: Interactive Swagger/OpenAPI documentation

## 🏗️ Architecture

This project follows **Clean Architecture** principles with clear separation of concerns:
```
ProductOrderApi/
├── ProductOrderApi.Domain/          # Core business logic and entities
│   ├── Entities/                    # Domain models (Product, Order, OrderItem)
│   ├── Enums/                       # Domain enumerations
│   └── Exceptions/                  # Domain-specific exceptions
├── ProductOrderApi.Application/     # Application business rules
│   ├── DTOs/                        # Data transfer objects
│   ├── Interfaces/                  # Service and repository contracts
│   ├── Services/                    # Business logic orchestration
│   └── Validators/                  # Input validation rules
├── ProductOrderApi.Infrastructure/  # Data access and external concerns
│   ├── Data/                        # DbContext and configurations
│   ├── Repositories/                # Repository implementations
│   └── UnitOfWork/                  # Transaction management
└── ProductOrderApi.Api/             # API endpoints and configuration
    ├── Controllers/                 # REST API controllers
    └── Middleware/                  # Global error handling
```

## 🛠️ Tech Stack

- **.NET 8.0** - Latest LTS framework
- **ASP.NET Core Web API** - RESTful API framework
- **Entity Framework Core 8.0** - ORM for data access
- **SQLite** - Lightweight relational database
- **FluentValidation** - Input validation
- **Swagger/OpenAPI** - API documentation

## 📋 Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- Visual Studio 2022 / VS Code / Rider (optional)

## 🚀 Getting Started

### 1. Clone the Repository
```bash
git clone https://github.com/YOUR-USERNAME/ProductOrderApi.git
cd ProductOrderApi
```

### 2. Restore Dependencies
```bash
dotnet restore
```

### 3. Run the Application
```bash
dotnet run --project ProductOrderApi.Api
```

The API will start on:
- HTTPS: `https://localhost:7259`
- HTTP: `http://localhost:5053`

### 4. Access Swagger UI

Open your browser and navigate to:
```
https://localhost:7259
```

The interactive API documentation will load automatically.

## 📚 API Endpoints

### Products

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/products` | Get all products |
| GET | `/api/products/{id}` | Get product by ID |
| POST | `/api/products` | Create new product |
| PUT | `/api/products/{id}` | Update product |
| DELETE | `/api/products/{id}` | Delete product |

### Orders

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/orders` | Get all orders |
| GET | `/api/orders/{id}` | Get order by ID |
| POST | `/api/orders` | Place new order |

## 🧪 Testing the API

### Create a Product
```bash
POST /api/products
Content-Type: application/json

{
  "name": "Gaming Laptop",
  "description": "High-performance laptop",
  "price": 1499.99,
  "stockQuantity": 50
}
```

### Place an Order
```bash
POST /api/orders
Content-Type: application/json

{
  "items": [
    {
      "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "quantity": 2
    }
  ]
}
```

## 🔒 Concurrency Handling

The API implements **optimistic concurrency control** using Entity Framework's `RowVersion`:

- Each product has a `RowVersion` timestamp
- When updating products (including stock changes), EF Core checks if the row has been modified
- If a concurrent modification is detected, a `DbUpdateConcurrencyException` is thrown
- The API returns a `409 Conflict` status with an appropriate error message

This prevents the "lost update" problem in concurrent scenarios.

## 🎯 Design Decisions

### Why Clean Architecture?
- **Testability**: Business logic isolated from infrastructure
- **Maintainability**: Clear separation of concerns
- **Flexibility**: Easy to swap implementations (e.g., change database)

### Why SQLite?
- **Zero configuration**: Works out of the box
- **Portable**: Single file database included in repository
- **Production-ready**: Full ACID compliance and relational features

### Why Repository + Unit of Work?
- **Abstraction**: Business logic doesn't depend on EF Core
- **Transaction Control**: Multiple operations in a single transaction
- **Testability**: Easy to mock for unit tests

### Why Optimistic Concurrency?
- **Performance**: No locks held during user think time
- **Scalability**: Better than pessimistic locking for web APIs
- **User Experience**: Conflicts are rare and handled gracefully

## 📁 Database

The SQLite database (`productorder.db`) is created automatically on first run with all tables and indexes configured.

Database schema:
- **Products**: Product catalog with stock tracking
- **Orders**: Order headers with status
- **OrderItems**: Order line items with pricing snapshot

## 🚧 Future Enhancements

Potential improvements for production use:
- Authentication & Authorization (JWT)
- Pagination for list endpoints
- Advanced search and filtering
- Order cancellation with stock return
- Audit logging
- Rate limiting
- Health checks
- Docker containerization

## 🤝 Contributing

This is a technical assessment project, but feedback is welcome!

## 📄 License

This project is created for educational and assessment purposes.

## 👤 Author

Abraham Michael Chukwuemeka
- GitHub: [@abbyy222](https://github.com/abbyy222/)
- Email: abrahammichael054@gmail.com

## 🙏 Acknowledgments

Built as part of a technical assessment to demonstrate:
- Clean Architecture implementation
- Domain-Driven Design principles
- Production-ready API development practices
- Professional C# and .NET development skills