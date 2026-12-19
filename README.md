# 📇 Contacts Management System – 3-Tier Architecture

A simple Contacts Management System built using **C#**, **SQL Server**, and **ADO.NET**, demonstrating the practical implementation of the **3-Tier Architecture** and the reusability of application layers across different presentation technologies.

This project consists of two applications that share the same Business Logic Layer and Data Access Layer, while using different Presentation Layers:

- 🖥️ **Console Application**
- 🪟 **Windows Forms Application**

The main goal is to demonstrate how a well-structured application can reuse its core logic without modifying the underlying layers when changing its user interface.

## 🏗️ Architecture

The project follows the 3-Tier Architecture pattern, separating the application into three independent layers:

### 1. Presentation Layer (PL)
Responsible for interacting with the user and displaying information.

- Handles user input and displays results.
- Communicates with the Business Logic Layer.
- Provides the user interface and its interactions.

### 2. Business Logic Layer (BLL)
Acts as an intermediary between the Presentation Layer and the Data Access Layer.

- Contains business operations and functions.
- Handles communication between the presentation and data access layers.
- Keeps business logic separate from database operations.

### 3. Data Access Layer (DAL)
Responsible for communicating with SQL Server using ADO.NET.

- Executes database operations.
- Handles inserting, updating, deleting, and retrieving contacts.
- Encapsulates database access logic.

## 💡 Project Implementation

### 🖥️ Console Application

The first implementation uses a console-based interface.

- Each operation is organized into a separate screen class.
- Navigation between screens is handled manually through user input.
- Basic OOP principles are applied to organize the application.
- The user selects the desired operation through a menu.

### 🪟 Windows Forms Application

The second implementation reuses the exact same Business Logic Layer and Data Access Layer from the Console Application, **without modifying either of them**.

Only the Presentation Layer was redesigned using Windows Forms.

This demonstrates the flexibility and reusability of the 3-Tier Architecture.

#### Main Features

- 📋 Automatically displays all contacts when the application starts.
- ➕ Add new contacts through a dedicated form.
- ✏️ Edit existing contacts using the same form used for adding new contacts.
- 🗑️ Delete contacts directly from the DataGridView context menu.
- 🔍 Search for contacts.
- 👤 Double-click a contact to display its information in a MessageBox.
- 🖼️ Display the contact's picture using its image path instead of displaying the path itself.
- ✅ Validate required fields before saving contact information.
- 🔄 Refresh the contacts list after database modifications.

## 📇 Contact Information

Each contact contains the following information:

- First Name
- Last Name
- Email
- Phone Number
- Date of Birth
- Address
- Image Path
- CountryID

## 📁 Project Structure

The repository is organized into two independent applications that share the same Business Logic Layer and Data Access Layer.

```text
Contacts-Management-System/
│
├── Database/
│   └── Contacts_DB.bak
│
├── BusinessLayer/
│
├── DataAccessLayer/
│
├── Console/
│   └── ContactsSolution.sln
│
├── WinForms/
│   └── ContactsWinFormSolution.sln
│
├── README.md
```

## 🗄️ Database Setup

A SQL Server database backup file (`.bak`) is included in the repository.

To set up the database:

1. Open SQL Server Management Studio (SSMS).
2. Right-click **Databases** and select **Restore Database**.
3. Select **Device** as the backup source.
4. Browse and select the included `.bak` file.
5. Complete the restore process.

## 🚀 How to Run

1. Restore the database using the provided backup file.
2. Open the desired application solution:
   - `ContactsSolution.sln` for the Console Application.
   - `ContactsWinFormSolution.sln` for the Windows Forms Application.
3. Make sure the SQL Server connection string is configured correctly in the application settings.
4. Build and run the application.

**Note:** Both applications use the same Business Logic Layer and Data Access Layer, so their project references must remain correctly configured.

## ⚙️ Technologies Used

- C#
- .NET
- Windows Forms
- SQL Server
- ADO.NET
- Object-Oriented Programming (OOP)
- 3-Tier Architecture

## 🎯 Learning Objectives

Through this project, I practiced and applied:

- Understanding and implementing the 3-Tier Architecture.
- Separating presentation, business logic, and data access responsibilities.
- Applying basic OOP principles.
- Working with SQL Server through ADO.NET.
- Reusing existing application layers across different projects.
- Changing the presentation technology without modifying the business and data access layers.
- Building interactive Windows Forms interfaces.
- Handling CRUD operations and database interactions.

## 🚀 Key Takeaway

One of the most important aspects of this project is demonstrating that the same Business Logic Layer and Data Access Layer can serve multiple applications with different user interfaces.

By reusing these layers, I was able to move from a Console Application to a Windows Forms Application without changing the underlying business or data access code.

**The core logic remains the same; only the way users interact with the application changes.**

## 🎥 Demo Video

A demonstration video of the project is available on LinkedIn: [View post](https://lnkd.in/p/dv6E89GC)

---

📚 This project was developed as a practical learning exercise to strengthen my understanding of software architecture, C#, and database development.
