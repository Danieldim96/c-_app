# Student Management System

A Windows Forms application for managing student records, built with C# and .NET 10.

## Description

This application provides a comprehensive student management system with the following features:

- Add, remove, and search students
- View student details including name, faculty number, specialty, course, and average grade
- Filter excellent students (average grade >= 5.50)
- Sort students by grade
- Display statistics about all students
- Predefined sample data for testing

## Requirements

- .NET 10.0 SDK or later
- Windows operating system (for Windows Forms support)
- Visual Studio 2022 or later (recommended)

## How to Run

### Using Visual Studio

1. Open `StudentManagementSystem.sln` in Visual Studio
2. Press `F5` or click the "Start" button to build and run the application

### Using Command Line

```bash
# Restore dependencies and build the project
dotnet build

# Run the application
dotnet run
```

## Project Structure

- `Form1.cs` - Main application form with UI logic
- `Student.cs` - Student entity class with validation
- `StudentManager.cs` - Repository and service implementation for managing students
- `IStudentRepository.cs` - Interface for student data operations
- `IStudentService.cs` - Interface for student business logic

## Features

- **Add Student**: Enter student details and add them to the system
- **Remove Student**: Select and remove a student from the list
- **Search**: Find students by name (first, middle, or last name)
- **Show Excellent Students**: Filter students with average grade >= 5.50
- **Sort by Grade**: Display students sorted by average grade (descending)
- **Statistics**: View total number of students and average grade across all students

## Author

Developed by: Даниел Мануилов Димитров
Faculty Number: F91619
