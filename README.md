# Student Records Management System

A full-stack ASP.NET Core MVC web application for managing student records, built as a learning project and portfolio piece. Includes complete CRUD operations, a real database relationship, search, and user authentication.

## Features

- **Full CRUD** — Create, view, edit, and delete student records
- **Course relationship** — Students are linked to Courses via a proper foreign key relationship (not just free text), with a dropdown selector
- **Search** — Find students by name, student number, or course
- **Authentication** — Register/Login/Logout using ASP.NET Core Identity, with secure password hashing
- **Authorization** — Public users can browse the student list and details; only logged-in users can add, edit, or delete records
- **Server-side validation** — Required fields, email format, phone number format, and grade range checks
- **Responsive UI** — Styled with Bootstrap and Bootstrap Icons

## Tech Stack

- ASP.NET Core MVC (.NET 10)
- Entity Framework Core (Code-First, with migrations)
- SQLite
- ASP.NET Core Identity
- Bootstrap 5 + Bootstrap Icons

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (.NET 8 or later)
- Visual Studio 2022 (or later), VS Code, or JetBrains Rider

## Getting Started

```bash
# Clone the repository
git clone https://github.com/MbaliJames/StudentRecordsMVC.git
cd StudentRecordsMVC

# Restore packages
dotnet restore

# Install the EF Core CLI tool (only needed once, globally, per machine)
dotnet tool install --global dotnet-ef

# Apply migrations to create the database
dotnet ef database update

# Run the app
dotnet run
```

Open the URL shown in the terminal in your browser. Register a new account to access the Create/Edit/Delete features — the student list itself is viewable without logging in.

## What I learned building this

- Structuring an app using the MVC pattern (Model, View, Controller separation)
- Using Entity Framework Core migrations to evolve a database schema over time
- Modeling a real one-to-many relationship (Student → Course) with foreign keys and navigation properties
- Implementing authentication and authorization with ASP.NET Core Identity
- Debugging real issues: model binding mismatches, missing `.Include()` calls, routing errors, and EF Core migration conflicts

## Possible future improvements

- Pagination for the student list
- Role-based access (Admin vs. Viewer)
- Export student list to CSV/PDF
- Deploy to a live hosting environment