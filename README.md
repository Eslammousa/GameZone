# 🎮 GameZone Solution

## 📘 Overview
**GameZone** is a full ASP.NET Core MVC project for managing games, categories, and favorites with user authentication (Identity).  
It follows the **Clean Architecture** principle for scalability, separation of concerns, and maintainability.

---

## 🧩 Solution Structure
The solution is divided into three main layers:

```
GameZoneSolution
│
├── GameZone.Core
│   ├── Domain
│   ├── DTO
│   ├── Enums
│   ├── Helpers
│   ├── ServiceContracts
│   ├── Services
│   └── Settings
│
├── GameZone.Infrastructure
│   ├── Data
│   ├── Migrations
│   └── Repositories
│
└── GameZone.UI
    ├── Controllers
    ├── Models
    ├── Views
    ├── wwwroot
    └── Program.cs
```

---

## 🧱 Layer Details

### 🏗 **1. GameZone.Core**
Contains the business logic, DTOs, service contracts, and domain entities.

#### 📁 Domain
- **Entities**: Includes core entities such as `ApplicationUser`, `ApplicationRole`.
- **RepositoryContracts**: Interface definitions for repositories like:
  - `ICategoriesRepository`
  - `IGamesRepository`
  - `IFavoriteRepository`

#### 📁 DTO (Data Transfer Objects)
Used for transferring data between layers:
- `GameAddRequest.cs`, `GameResponse.cs`, `CategoryAddRequest.cs`, `RegisterDTO.cs`, etc.

#### 📁 Enums
- `UserTypeOptions.cs` defines user roles or constants.

#### 📁 Helpers
- **Attributes**: Custom validation attributes (`AllowedExtensionsAttribute`, `MaxFileSizeAttribute`).
- **ValidationHelper.cs**: Utilities for validating inputs.

#### 📁 ServiceContracts
Interfaces for the service layer:
- `IGamesService.cs`
- `ICategoriesService.cs`
- `IFavoriteService.cs`
- `IDevicesService.cs`

#### 📁 Services
Implements the business logic defined in the service contracts.

#### ⚙️ Settings
- `FileSettings.cs`: Handles image upload configurations.

---

### 🏗 **2. GameZone.Infrastructure**
Responsible for data access and repository implementation.

#### 📁 Data
- **Config/**: EF Core entity configurations such as `ConfigGame.cs`, `ConfigCategory.cs`, etc.
- **DBContext/**: 
  - `ApplicationDbContext.cs`: Main EF Core database context.
  - `SeedData.cs`: Seeds default or test data.
- **Migrations/**: Stores database migration files.

#### 📁 Repositories
Implements repository interfaces from Core:
- `GamesRepository.cs`
- `CategoriesRepository.cs`
- `FavoriteRepository.cs`
- `DevicesRepository.cs`

---

### 🏗 **3. GameZone.UI**
The presentation layer built with ASP.NET Core MVC.

#### 📁 Controllers
Handles request flow between the models and views:
- `HomeController.cs`
- `GamesController.cs`
- `CategoriesController.cs`
- `FavoriteController.cs`
- `AccountController.cs`

#### 📁 Views
Razor pages for user interface:
- **Account** → Login, Register  
- **Games** → Create, Edit, Delete, Details, Index  
- **Categories** → Create, Edit, Delete, Index  
- **Favorite** → Index  
- **Shared** → `_Layout.cshtml`, `Error.cshtml`

#### 📁 Models
- `ErrorViewModel.cs` for error handling.

#### 🌐 wwwroot
Static resources such as CSS, JS, and images.

---

## 🔑 Features
✅ User Authentication (Identity)  
✅ CRUD Operations for Games and Categories  
✅ Add/Remove Favorites  
✅ File Upload with Validation  
✅ Organized Clean Architecture  
✅ SQL Server + Entity Framework Core  
✅ Data Seeding  
✅ MVC Razor Views  

---

## ⚙️ Technologies Used
- **.NET 8.0 / ASP.NET Core MVC**
- **Entity Framework Core**
- **SQL Server**
- **Dependency Injection**
- **ASP.NET Identity**
- **Razor Pages**
- **Bootstrap 5**

---

## 🚀 Getting Started

### 1️⃣ Clone Repository
```bash
git clone https://github.com/Eslammousa/GameZoneSolution.git
```

### 2️⃣ Update Database
```bash
cd GameZone.UI
dotnet ef database update
```

### 3️⃣ Run the Application
```bash
dotnet run
```

Open the browser and navigate to:
```
https://localhost:5001/
```

---

## 👨‍💻 Architecture Overview
- **Core** → Business Logic + Contracts + DTOs  
- **Infrastructure** → Data Access + Repository Implementation  
- **UI** → MVC Controllers + Views  

---

## 🧠 Future Improvements
- RESTful API layer  
- Advanced search for games  
- Ratings and reviews system  
- Admin dashboard  
- Improved UI with AJAX

---

