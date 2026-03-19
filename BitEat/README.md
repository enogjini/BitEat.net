# BitEat - Restaurant Management System

A complete ASP.NET Core 10 web application for restaurant management with **zero external dependencies** (uses in-memory dummy data).

## Features

✅ **Multi-role system** (Admin, Manager, Waiter)  
✅ **Order management** with real order history  
✅ **Table management** (occupancy tracking)  
✅ **POS interface** (Point of Sale)  
✅ **Reservation system**  
✅ **Manager dashboard** with sales charts and analytics  
✅ **Admin dashboard** with KPIs  
✅ **Order status tracking** (Open → Paid)  

## Project Structure

```
db/
├── RestaurantAPI/          # Main ASP.NET Core app
│   ├── Pages/              # Razor Pages (UI)
│   │   ├── Index.cshtml       (Login)
│   │   ├── Dashboard.cshtml   (Role-based dashboards)
│   │   ├── POS.cshtml         (Point of Sale)
│   │   ├── OrderHistory.cshtml
│   │   ├── Tables.cshtml
│   │   ├── Rezervime.cshtml   (Reservations)
│   │   └── Logout.cshtml
│   ├── Models/             # Data models
│   │   ├── User.cs
│   │   ├── Employee.cs
│   │   ├── MenuItem.cs
│   │   ├── Order.cs
│   │   ├── OrderItem.cs
│   │   ├── Table.cs
│   │   ├── Reservation.cs
│   │   └── CurrentUser.cs
│   ├── Data/
│   │   └── DummyData.cs    # In-memory mock data
│   ├── Infrastructure/
│   │   └── SessionExtensions.cs
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── wwwroot/            # Static files (CSS, JS)
│   ├── Program.cs          # Startup config
│   ├── appsettings.json
│   └── RestaurantAPI.csproj
└── db.sln                  # Visual Studio solution
```

## Tech Stack

- **Framework**: ASP.NET Core 10
- **UI**: Razor Pages + HTML/CSS/Bootstrap
- **Charts**: Chart.js (CDN)
- **Database**: In-memory (no external DB required)
- **Session**: Distributed memory cache

## Prerequisites

- `.NET 10.0` SDK (or higher)
- PowerShell or Command Prompt

## Getting Started

### 1. Clone the repository
```bash
git clone <repo-url>
cd db
```

### 2. Run the application
```powershell
cd RestaurantAPI
dotnet run
```

### 3. Open in browser
Navigate to: **`http://localhost:5167`**

## Login Credentials

### 👨‍💼 Admin
- **Username**: `admin`
- **Password**: `admin123`
- **Features**: Full system access, KPI dashboard, order management

### 👔 Manager
- **Username**: `menaxher`
- **Password**: `menaxher123`
- **Features**: Sales charts, top items, 7-day analytics

### 🍽️ Waiter (Kamarier)
- **Select from dropdown**: Arjan Kola, Blerta Rama, or Klajdi Dushi
- **Password**: `123`
- **Features**: POS, take orders, view reservations

## Key Pages

| Page | Route | Role | Purpose |
|------|-------|------|---------|
| Login | `/Index` | All | Authentication |
| Dashboard | `/Dashboard` | All | Role-based dashboard |
| POS | `/POS` | Waiter | Order management |
| Order History | `/OrderHistory` | Admin/Manager | View & mark orders paid |
| Tables | `/Tables` | Admin/Manager | Table occupancy |
| Reservations | `/Rezervime` | All | Manage bookings |

## Order Workflow

1. **Waiter opens POS** → Selects table
2. **Adds menu items** → Creates cart
3. **Clicks Checkout** → Order saved as **Open**
4. **Table marked occupied**
5. **Admin/Manager marks "Paid"** → Table freed

## Database

**No external database required!** All data is stored in memory using `DummyData.cs`:
- Users, Employees, Menu, Tables, Orders, Reservations

To add persistent storage later, replace in-memory lists with Entity Framework Core + PostgreSQL.

## Building for Deployment

```powershell
cd RestaurantAPI
dotnet publish -c Release
```

The published app will be in `bin/Release/net10.0/publish/`

## Development

To enable live reload:
```powershell
dotnet watch run
```

To clean build artifacts:
```powershell
dotnet clean
```

## Future Enhancements

- 📱 Mobile app (React Native / Flutter)
- 🗄️ PostgreSQL integration (Entity Framework Core)
- 🔐 JWT authentication
- 📊 Advanced reporting (Excel/PDF export)
- 💳 Payment processing
- 📧 Email notifications

## License

MIT License (or your preferred license)

## Support

For issues or questions, please create an issue in the repository.
