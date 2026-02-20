# Project & Task Management API - Submission

This project is a .NET 9 Web API built for the machine test at **Venpep**. It manages system users, projects, and tasks with full role-based access control.

## 🚀 How to Run the Project
1.  **Extract** the ZIP file.
2.  Open the folder in **Visual Studio 2022** (using the `.sln` file) or **VS Code**.
3.  Press **F5** or run `dotnet run` in the terminal.
4.  The API will automatically open the **Swagger Documentation** at:
    `https://localhost:7114/swagger/index.html`

## 🗄️ Database Context
The project uses **SQLite** for portability.
- The file `app.db` is included in this ZIP.
- It already contains the initial **Admin**, **Manager**, and **Employee** accounts used for testing.
- No separate SQL setup is required; the application connects to this local file automatically.

## 🔑 Login Credentials (Pre-seeded)
You can use these accounts to test the API immediately:
- **Admin**: `admin` / `admin123`
- **Manager**: `manager1` / `manager123`
- **Employee**: `employee1` / `employee123`

## 📚 Features
- **JWT Authentication**: Full security implementation.
- **Roles**: Admin (Full Access), Manager (Projects/Tasks), Employee (View/Update).
- **Filtering**: Search tasks by Status, Priority, User, or Project.
- **Logging**: Integrated Serilog (Logs are stored in the `/Logs` folder).


---
**Thank you for the opportunity!**
Submitted by: Mareeswari
