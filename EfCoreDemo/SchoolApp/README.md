# SchoolApp

## Description
SchoolApp is a simple application that manages students and courses using an SQLite database. It allows for the creation, reading, updating, and deletion of student and course records.

## Project Structure
```
SchoolApp
├── Models
│   ├── Student.cs
│   └── Course.cs
├── Data
│   └── SchoolContext.cs
├── Program.cs
├── SchoolApp.csproj
└── README.md
```

## Models
- **Student**: Represents a student with properties for Id, FirstName, LastName, and Age.
- **Course**: Represents a course with properties for Id, Title, and Credits.

## Data Context
- **SchoolContext**: Inherits from DbContext and manages the database connection. It includes DbSet properties for Students and Courses, configured to use an SQLite database file named `school.db`.

## Setup Instructions
1. Ensure you have the .NET SDK installed on your machine.
2. Clone the repository or download the project files.
3. Navigate to the project directory in your terminal.
4. Restore the project dependencies by running:
   ```
   dotnet restore
   ```
5. Build the project using:
   ```
   dotnet build
   ```

## Usage
1. Run the application using:
   ```
   dotnet run
   ```
2. The application will create the database if it does not exist and allow you to manage student and course records.

## Features
- Create, read, update, and delete students and courses.
- Uses SQLite for data storage.

## Future Enhancements
- Implement a user interface for easier interaction.
- Add more features such as course enrollment for students.