# EcommerceApp

An ASP.NET Core MVC-based E-commerce Web Application built using C#, Entity Framework Core, SQL Server, and ASP.NET Core Identity.

The application supports three types of users — **Admin, Seller, and Client** — with role-based authorization, product management, and shopping cart functionality.

## Features

### 1. Admin
- Manage users and user roles.
- View, create, edit, and delete all products.
- Browse products and add items to cart.
- Access user management and profile.

### 2. Seller
- Create and manage own products.
- Edit and delete own products.
- Browse products and add items to cart.
- Access profile and product management.

### 3. Client
- Browse available products.
- View product details.
- Add products to cart.
- Increase or decrease cart quantities.
- Remove products from cart.
- Access user profile.

### 4. General Features
- User registration and login.
- Role-based authorization.
- Product listing with pagination.
- Shopping cart management.
- Database management using Entity Framework Core.

## Technologies Used

### Backend
- C#
- ASP.NET Core MVC (.NET 10)
- Entity Framework Core
- ASP.NET Core Identity

### Database
- Microsoft SQL Server

### Frontend
- HTML5
- CSS3
- Bootstrap 5
- JavaScript
- Razor Views

### Tools
- Visual Studio
- SQL Server Management Studio (SSMS)
- Git and GitHub

## Prerequisites

Before running the project, make sure you have:

- .NET 10 SDK
- Microsoft SQL Server
- Visual Studio with .NET 10 support
- Entity Framework Core Tools

## Getting Started

### 1. Clone the Repository

git clone https://github.com/praveends255/EcommerceApp.git

### 2. Open the Project

Open the `EcommerceApp` solution or project in Visual Studio.

### 3. Configure the Database

Open `appsettings.json` and update the SQL Server connection string according to your local SQL Server instance.

Keep the connection string key as `Constr`, unless you also update its usage in the application.

### 4. Apply Database Migrations

Open **Package Manager Console** in Visual Studio and execute:

```
Update-Database
```

This creates the required database tables using the existing Entity Framework Core migrations.

### 5. Run the Application

You can run the application using Visual Studio or execute:

```
dotnet run
```

**Note:** Make sure SQL Server is installed and running before starting the application.

## Project Structure

```
EcommerceApp/
│
├── Controllers/       # Application controllers
├── Data/              # Database context
├── Migrations/        # Entity Framework Core migrations
├── Models/            # Application models and ViewModels
├── Services/          # Application services
├── Views/             # Razor views
├── wwwroot/           # CSS, JavaScript and static assets
├── Screenshots/       # Application screenshots
│
├── appsettings.json
├── Program.cs
├── EcommerceApp.csproj
└── README.md
```

## Application Screenshots

### Home Page
![Home Page](Screenshots/Home.png)

### All Products
![All Products](Screenshots/AllProducts.png)

### Product Details
![Product Details](Screenshots/ProductDetails.png)

### Shopping Cart
![Shopping Cart](Screenshots/Cart.png)

### Admin Products
![Admin Products](Screenshots/AdminProducts.png)

### Seller Products
![Seller Products](Screenshots/SellerProducts.png)

## Future Improvements

- Checkout and order management.
- Payment gateway