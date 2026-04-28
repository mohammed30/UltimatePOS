# UltimatePOS

UltimatePOS is a modern, bilingual Point of Sale (POS) system designed for retail businesses. It features a desktop client built with Windows Forms and a robust backend powered by ASP.NET Core Web API.

## 🚀 Features

- **Bilingual Interface**: Seamless switching between Arabic and English with full RTL/LTR support.
- **Modern UI**: Custom-designed WinForms components (e.g., `ProductCard`) for a premium user experience.
- **Web API Backend**: Scalable ASP.NET Core API handling business logic and data persistence.
- **Database Architecture**: Entity Framework Core with PostgreSQL integration.
- **Product Management**: Catalog management with categories and real-time inventory tracking.
- **Sales Module**: Interactive POS screen with cart management and transaction processing.

## 🛠️ Technology Stack

- **Frontend**: .NET WinForms (C#)
- **Backend**: ASP.NET Core 10 Web API
- **ORM**: Entity Framework Core
- **Database**: PostgreSQL
- **Architecture**: Modular Monolith / Clean Architecture principles

## 📁 Project Structure

- `UltimatePOS.WinForms`: The desktop application (Client).
- `UltimatePOS.API`: The RESTful API service (Server).
- `UltimatePOS.Core`: Shared entities and domain logic.
- `UltimatePOS.Infrastructure`: Database context, migrations, and repository implementations.

## 🏁 Getting Started

### Prerequisites
- .NET 10 SDK
- PostgreSQL Server

### Setup
1. Clone the repository:
   ```bash
   git clone https://github.com/mohammed30/UltimatePOS.git
   ```
2. Update the connection string in `UltimatePOS.API/appsettings.json`.
3. Apply migrations:
   ```bash
   dotnet ef database update --project UltimatePOS.Infrastructure --startup-project UltimatePOS.API
   ```
4. Run the API and WinForms projects.

## 📝 License
This project is licensed under the MIT License.
