<div align="center">

# 📦 Asset Management System

### 🚀 A Console-Based Asset Management System built with **C#**, **.NET**, **Object-Oriented Programming**, and **Generics**

<img src="https://readme-typing-svg.demolab.com?font=Poppins&weight=700&size=24&pause=1000&color=4A90E2&center=true&vCenter=true&width=900&lines=Console+Application;CRUD+Operations;Object-Oriented+Programming;Generic+Programming;Built+using+C%23+and+.NET" />

<br>

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Visual Studio Code](https://img.shields.io/badge/VS_Code-007ACC?style=for-the-badge&logo=visual-studio-code&logoColor=white)
![OOP](https://img.shields.io/badge/OOP-Principles-blue?style=for-the-badge)
![Generics](https://img.shields.io/badge/Generics-C%23-success?style=for-the-badge)

---

*A clean and modular Asset Management System demonstrating Object-Oriented Programming, Generic Programming and CRUD Operations.*

</div>

---

# 📚 Table of Contents

- Overview
- Features
- Tech Stack
- Project Structure
- OOP Concepts
- Class Diagram
- Application Flow
- Supported Assets
- Installation
- Screenshots
- Future Enhancements
- Author

---

# 🚀 Overview

The **Asset Management System** is a menu-driven console application developed using **C#** and **.NET**.

The application manages different categories of assets including:

- 📚 Books
- 💻 Hardware
- 🖥 Software Licenses

This project demonstrates the practical implementation of:

- Object-Oriented Programming
- Generic Programming
- CRUD Operations
- Interfaces
- Abstract Classes
- Layered Architecture

---

# ✨ Features

| Feature | Status |
|---------|:------:|
| 📚 Book Management | ✅ |
| 💻 Hardware Management | ✅ |
| 🖥 Software License Management | ✅ |
| ➕ Add Assets | ✅ |
| 🔍 Search Assets | ✅ |
| ✏ Update Assets | ✅ |
| ❌ Delete Assets | ✅ |
| 📋 Display All Assets | ✅ |
| 🛡 Input Validation | ✅ |
| 🎯 Generic Service Layer | ✅ |

---

# 🛠 Tech Stack

<p align="center">

<img src="https://skillicons.dev/icons?i=cs,dotnet,vscode,git,github" />

</p>

| Category | Technology |
|----------|------------|
| Language | C# |
| Framework | .NET |
| IDE | VS Code |
| Programming | Object-Oriented Programming |
| Collections | Generic List<T> |

---

# 📂 Project Structure

```text
AssetManagementSystem
│
├── Helpers
│   └── InputHelper.cs
│
├── Interfaces
│   └── IAssetService.cs
│
├── Models
│   ├── Asset.cs
│   ├── Book.cs
│   ├── Hardware.cs
│   └── SoftwareLicense.cs
│
├── Services
│   └── AssetService.cs
│
├── Program.cs
│
└── AssetManagementSystem.csproj
```

---

# 🧠 OOP Concepts Used

| Concept | Description |
|----------|-------------|
| 🔹 Abstraction | Asset is implemented as an Abstract Class |
| 🔹 Inheritance | Book, Hardware and SoftwareLicense inherit Asset |
| 🔹 Polymorphism | Display() is overridden in each derived class |
| 🔹 Encapsulation | Data is exposed using Properties |
| 🔹 Interface | IAssetService<T> defines the contract |
| 🔹 Generics | AssetService<T> works for every asset type |

---

# 🏛 Class Diagram

```mermaid
classDiagram

Asset <|-- Book
Asset <|-- Hardware
Asset <|-- SoftwareLicense

class Asset{
+Id
+Name
+Display()
}

class Book{
+Author
+Publisher
+Year
}

class Hardware{
+Manufacturer
+PurchaseDate
+WarrantyMonths
}

class SoftwareLicense{
+Vendor
+ExpiryDate
+NumberOfUsers
}
```

---

# ⚙ Application Flow

```mermaid
flowchart TD

Start --> MainMenu

MainMenu --> AddAsset
MainMenu --> SearchAsset
MainMenu --> UpdateAsset
MainMenu --> DeleteAsset
MainMenu --> DisplayAssets
MainMenu --> Exit
```

---

# 📋 Console Menu

```text
=========================================
      ASSET MANAGEMENT SYSTEM
=========================================

1. Add Asset
2. Search Asset
3. Update Asset
4. Delete Asset
5. Display All Assets
6. Exit

=========================================
```

---

# 📦 Supported Assets

## 📚 Book

- ID
- Name
- Author
- Publisher
- Year

---

## 💻 Hardware

- ID
- Name
- Manufacturer
- Purchase Date
- Warranty (Months)

---

## 🖥 Software License

- ID
- Name
- Vendor
- Expiry Date
- Licensed Users

---

# 🚀 Getting Started

### Clone Repository

```bash
git clone https://github.com/YOUR_USERNAME/AssetManagementSystem.git
```

---

### Navigate to Project

```bash
cd AssetManagementSystem
```

---

### Build

```bash
dotnet build
```

---

### Run

```bash
dotnet run
```

---

# 📸 Screenshots

Create a folder named:

```text
screenshots
```

Example:

```text
screenshots
│
├── menu.png
├── add-book.png
├── display-assets.png
```

Then simply write:

```md
## Main Menu

![Menu](screenshots/menu.png)

---

## Display Assets

![Display](screenshots/display-assets.png)
```

---

# 📈 Future Enhancements

- SQL Server Integration
- Entity Framework Core
- Windows Forms UI
- WPF Desktop Version
- ASP.NET Core Web API
- Authentication
- Export to Excel/PDF
- Logging
- Unit Testing

---

# 🎯 Learning Outcomes

✔ Object-Oriented Programming

✔ Generic Programming

✔ Constructor Chaining

✔ Method Overriding

✔ Interfaces

✔ Collections

✔ CRUD Operations

✔ Layered Architecture

✔ Console Application Development

---

# 👨‍💻 Author

<div align="center">

## Keshav Khandelwal

**Computer Science Engineering Student**

💡 Interested in

.NET • Full Stack Development • Artificial Intelligence • Machine Learning • Generative AI • Agentic AI

---

⭐ If you found this project useful, don't forget to star the repository!

Made with ❤️ using C# and .NET

</div>