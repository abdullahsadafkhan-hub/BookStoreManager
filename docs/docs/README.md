# BookStoreManager
# 📚 BookStore Manager Pro — OOP2 Final Project

[![C#](https://img.shields.io/badge/Language-C%23-blue.svg)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![Windows Forms](https://img.shields.io/badge/Platform-Windows%20Forms-512BD4.svg)](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/)
[![SQL Server](https://img.shields.io/badge/Database-Microsoft%20SQL%20Server-CC292B.svg)](https://www.microsoft.com/en-us/sql-server)
[![License](https://img.shields.io/badge/License-Academic%20Submission-green.svg)]()

> A desktop-based Bookstore Management System developed using **C# Windows Forms** and **Microsoft SQL Server**. The application provides book inventory management, membership registration, and billing functionality with database integration.

---

## 👨‍💻 Project Information

| Information | Details |
| :--- | :--- |
| **Project Name** | BookStore Manager Pro |
| **Course** | Object Oriented Programming 2 (OOP2) |
| **Language** | C# |
| **Framework** | Windows Forms |
| **Database** | Microsoft SQL Server |
| **Database Name** | BookStoreDB |
| **IDE** | Visual Studio |
| **Repository** | [BookStoreManager](https://github.com/abdullahsadafkhan-hub/BookStoreManager) |

---

## 📌 Submission Checklist Links

- **GitHub Repository:** https://github.com/abdullahsadafkhan-hub/BookStoreManager
- **Contributors:** https://github.com/abdullahsadafkhan-hub/BookStoreManager/graphs/contributors
- **Source Code:** https://github.com/abdullahsadafkhan-hub/BookStoreManager
- **Database Schema:** [schema.sql](database/schema.sql)
- **README File:** [README.md](README.md)
- **Project Report (PDF):** [[View Project Report](docs/BookStoreManager_Project_Report.pdf)](https://github.com/abdullahsadafkhan-hub/BookStoreManager/blob/7d6bd334a23f3b6816a8d3e29109bf5a51df9799/docs/docs/BookStoreManager_Project_Report.pdf)
- **ER Diagram:** [View ER Diagram](docs/BookStoreManager_ER_Diagram_Chen_Style.png)
- **Author Commits:** https://github.com/abdullahsadafkhan-hub/BookStoreManager/commits?author=abdullahsadafkhan-hub

---

## 📚 System Overview & Core Features

### 1. Membership Registration
- Membership registration interface.
- Collects member full name.
- Allows users to set a password.
- Provides a membership creation option.

### 2. Inventory Management
- Add new books to the database.
- Store book titles and author information.
- Manage book prices and stock quantities.
- Display available books in a DataGridView.
- Delete selected book records.
- Search inventory by book title or author.

### 3. Billing & Point of Sale System
- Search books by title.
- Select books for checkout.
- Display selected book information.
- Enter the quantity to sell.
- Calculate the total price.
- Confirm sales transactions.
- Display available inventory during billing.

### 4. Database Integration
- Microsoft SQL Server database connectivity.
- Store and retrieve book information.
- Store sales transaction records.
- Maintain inventory information.
- Support database operations through the application.

---

## 🧱 Object-Oriented Programming Implementation

The project applies core OOP concepts through its C# Windows Forms application.

- **Encapsulation:** Organizes data and related operations within classes.
- **Abstraction:** Provides a user-friendly interface that hides underlying database operations.
- **Inheritance:** Uses Windows Forms base classes for application forms.
- **Polymorphism:** Can be demonstrated through method overriding and other applicable polymorphic implementations in the project.

---

## 🗄️ Database Architecture

The application uses **BookStoreDB**, developed in Microsoft SQL Server.

The database currently contains two main tables:

| Table | Description |
| :--- | :--- |
| `Books` | Stores book information, including title, author, price, and stock quantity. |
| `Sales` | Stores sales transaction information, including book ID, quantity, and total price. |

### Books Table

| Column | Data Type | Description |
| :--- | :--- | :--- |
| Id | INT | Primary Key, Identity |
| Title | NVARCHAR(200) | Book title |
| Author | NVARCHAR(200) | Author name |
| Price | DECIMAL(10,2) | Book price |
| StockQuantity | INT | Available stock |

### Sales Table

| Column | Data Type | Description |
| :--- | :--- | :--- |
| Id | INT | Primary Key, Identity |
| BookId | INT | Related book identifier |
| Qty | INT | Quantity sold |
| TotalPrice | DECIMAL(10,2) | Total sales amount |

**Database relationship:** `Sales.BookId` is intended to reference `Books.Id`. The current schema does not yet enforce this relationship through a foreign key constraint.

---

## 📂 Project Directory Structure

```text
BookStoreManager/
│
├── Data/
│
├── Models/
│
├── Views/
│
├── database/
│   └── schema.sql
│
├── docs/
│   ├── BookStoreManager_Project_Report.pdf
│   └── BookStoreManager_ER_Diagram_Chen_Style.png
│
└── README.md
```

*Note: Update the directory structure to match the actual folders and files in your repository.*

---

## 🚀 Getting Started & Run Instructions

### Prerequisites

- Visual Studio 2022
- C# development environment
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- .NET Framework or .NET runtime compatible with the project

### 1. Clone the Repository

```bash
git clone https://github.com/abdullahsadafkhan-hub/BookStoreManager.git
```

### 2. Database Setup

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Open the `database/schema.sql` file.
4. Execute the SQL script.
5. Verify that the `BookStoreDB` database and its tables have been created.

### 3. Configure Database Connection

Check the database connection string in your C# project.

Make sure the SQL Server instance and database name match your local environment.

### 4. Build & Run

1. Open the project or solution in Visual Studio.
2. Check the database connection.
3. Build the project.
4. Press **F5** or click **Start** to run the application.

---

## 📸 Application Screenshots

### Membership Registration
<img width="477" height="417" alt="Screenshot 2026-12-22 041417" src="https://github.com/user-attachments/assets/a5e05871-5675-45a9-9074-196d489c6b20" />


The membership registration interface allows users to enter their full name and password to create a membership.

### Inventory Management
<img width="1357" height="801" alt="Screenshot 2026-12-22 041505" src="https://github.com/user-attachments/assets/500f552c-f7ec-4ebc-ad5e-923cdf6fc190" />


The inventory dashboard provides book management, search, add, and delete functionality.

### Billing System
<img width="1351" height="798" alt="Screenshot 2026-12-22 041518" src="https://github.com/user-attachments/assets/5b97bca8-9915-409c-95b1-0baacae7aaea" />


The billing interface allows users to search for books, select quantities, calculate totals, and confirm sales.

---

## 📜 Academic Declaration

This project has been developed as an academic submission for the Object Oriented Programming 2 (OOP2) course at American International University-Bangladesh (AIUB).

The project demonstrates the practical application of C# Windows Forms, Object-Oriented Programming concepts, and Microsoft SQL Server database integration.

---

**Developed as an OOP2 Final Project — BookStore Manager Pro.**
