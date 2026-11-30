
# EcommerceApp

An ASP.NET Core MVC-based E-commerce Web Application built using C#, Entity Framework Core, SQL Server, and ASP.NET Core Identity.

The application supports three types of users — Admin, Seller, and Client — with role-based access and product management functionality.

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

## Database Setup

1. Clone this repository:

   ```bash
   git clone https://github.com/praveends255/EcommerceApp.git
   ```

2. Open the solution in Visual Studio.

3. Update the connection string in `appsettings.json` according to your SQL Server instance.

4. Open Package Manager Console in Visual Studio.

5. Run the following command to apply database migrations:

   ```powershell
   Update-Database
   ```

6. Run the application:

   ```bash
   dotnet run
   ```

**Note:** Make sure SQL Server is installed and running before starting the application.
