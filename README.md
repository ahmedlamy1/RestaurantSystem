# 🍽️ Restaurant Management System - Backend API

A fully-featured **Restaurant Management System** built with **ASP.NET Core 10** following **Clean Architecture** principles.

---

## 🛠️ Tech Stack

| Technology | Description |
|------------|-------------|
| **ASP.NET Core 10** | Backend Framework |
| **Entity Framework Core 10** | ORM & Database Management |
| **SQL Server** | Database |
| **JWT Authentication** | Secure Authentication |
| **SignalR** | Real-time Notifications |
| **Clean Architecture** | Project Structure |
| **Repository Pattern** | Data Access Layer |
| **Unit of Work** | Transaction Management |

---

## ✨ Features

- ✅ **JWT Authentication** with Role-based Authorization
- ✅ **4 Roles**: Admin, Manager, Cashier, Customer
- ✅ **Category Management** (CRUD)
- ✅ **Menu Item Management** (CRUD + Toggle Availability)
- ✅ **Order Management** (Create, Track, Cancel)
- ✅ **Payment Processing**
- ✅ **Review & Rating System**
- ✅ **Admin Dashboard** with Statistics
- ✅ **Real-time Notifications** with SignalR
- ✅ **File Upload** for Images
- ✅ **Global Error Handling**
- ✅ **Swagger API Documentation**

---

## 🚀 Getting Started

### Prerequisites
- .NET 10 SDK
- SQL Server
- Visual Studio Code

### Installation

1. **Clone the repository**
```bash
git clone https://github.com/ahmedlamy1/RestaurantSystem.git
cd RestaurantSystem
```

2. **Update the connection string** in `RestaurantSystem.API/appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=RestaurantSystemDB;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

3. **Run Database Migrations**
```bash
dotnet ef database update --project RestaurantSystem.Infrastructure --startup-project RestaurantSystem.API
```

4. **Run the API**
```bash
dotnet run --project RestaurantSystem.API
```

5. **Open Swagger UI**
```
http://localhost:5228/swagger
```

---

## 📌 API Endpoints

### 🔐 Auth
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/Auth/register` | Register new user | ❌ |
| POST | `/api/Auth/login` | Login | ❌ |

### 🍕 Category
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/Category` | Get all categories | ❌ |
| POST | `/api/Category` | Create category | ✅ Admin/Manager |
| PUT | `/api/Category/{id}` | Update category | ✅ Admin/Manager |
| DELETE | `/api/Category/{id}` | Delete category | ✅ Admin |

### 🍔 MenuItem
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|---