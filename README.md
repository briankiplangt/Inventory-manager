# 📦 Inventory Manager - WPF Application

A modern Windows Presentation Foundation (WPF) application for inventory management with a clean, professional interface.

## 🚀 Features

- **Product Management**: Add, edit, delete, and search products
- **Category Organization**: Organize products by categories
- **Stock Tracking**: Monitor inventory levels and low stock alerts
- **Modern UI**: Clean, responsive interface with Material Design elements
- **Data Persistence**: SQLite database for reliable data storage
- **Search & Filter**: Advanced search and filtering capabilities
- **User Management**: Role-based access control
- **Reports & Analytics**: Comprehensive reporting system

## 🛠️ Tech Stack

- **Framework**: .NET 6.0 / WPF
- **Database**: SQLite with Entity Framework Core
- **Architecture**: MVVM (Model-View-ViewModel)
- **UI Framework**: Material Design in XAML
- **Language**: C#

## 📁 Project Structure

```
InventoryManager/
├── InventoryManager/           # Main WPF Application
│   ├── Views/                  # XAML Views
│   ├── ViewModels/            # View Models
│   ├── Models/                # Data Models
│   ├── Services/              # Business Logic
│   ├── Commands/              # MVVM Commands
│   ├── Converters/            # Value Converters
│   └── Resources/             # Styles & Templates
├── InventoryManager.Core/      # Core Business Logic
│   └── Models/                # Shared Models
└── InventoryManager.sln       # Solution File
```

## 🚀 Getting Started

### Prerequisites

- Visual Studio 2022 or later
- .NET 6.0 SDK or later
- Windows 10/11

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/briankiplangt/inventory-manager-wpf.git
   cd inventory-manager-wpf
   ```

2. **Open in Visual Studio**
   ```bash
   # Open the solution file
   InventoryManager.sln
   ```

3. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

4. **Build and run**
   ```bash
   dotnet build
   dotnet run --project InventoryManager/InventoryManager.csproj
   ```

## 🎯 Usage

1. **Login**: Use default credentials (admin/admin) or create new user
2. **Add Products**: Click "Add Product" to create new inventory items
3. **Manage Categories**: Organize products into categories
4. **Track Stock**: Monitor inventory levels and receive low stock alerts
5. **Search**: Use the search bar to quickly find products
6. **Reports**: Generate inventory reports and analytics

## 🏗️ Architecture

The application follows the **MVVM pattern**:

- **Models**: Data entities and business objects
- **Views**: XAML user interface components
- **ViewModels**: Presentation logic and data binding
- **Services**: Data access and business logic

## 🎨 UI Design

- Modern Material Design interface
- Responsive layout for different screen sizes
- Intuitive navigation and user experience
- Professional color scheme and typography
- Dark/Light theme support

## 📊 Database Schema

- **Products**: Product information, pricing, stock levels
- **Categories**: Product categorization
- **Suppliers**: Supplier information
- **Users**: User accounts and roles
- **Transactions**: Stock movements and history
- **Audit Logs**: System activity tracking

## 🔧 Configuration

The application uses SQLite for data storage. The database file is created automatically on first run in the application directory.

## 🔒 Security Features

- User authentication and authorization
- Role-based access control
- Password encryption
- Audit logging
- Data validation

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License.

## 👨‍💻 Author

**Brian Kiplang'at**
- GitHub: [@briankiplangt](https://github.com/briankiplangt)

---

*A professional inventory management solution built with modern WPF technologies.*