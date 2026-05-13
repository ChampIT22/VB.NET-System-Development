# VB.NET Student System Development

This is a VB.NET Windows Forms application implementing a student management system with authentication, data collection, validation, and access control.

## Features

- **Authentication Flow**: Login and Registration forms. Successful login redirects to dashboard.
- **Diverse Input Controls**: Uses TextBoxes, RadioButtons, ComboBoxes, CheckBoxes (in forms).
- **Input Validation & Logical Processing**:
  - Validation for empty fields and numeric inputs (e.g., Age).
  - Conditional logic: Selecting County filters Wards; Selecting Gender filters Hostels.
- **Data-Driven Access Control**: Unit Registration blocked if student's fee balance > 0.
- **Database Storage**: Uses SQL Server for data persistence.

## Setup Instructions

1. **Database Setup**:
   - Install SQL Server (e.g., SQL Server Express).
   - Run the `DatabaseSetup.sql` script to create the database and tables, and insert sample data.

2. **VB.NET Project**:
   - Create a new Windows Forms App (.NET Framework) project in Visual Studio.
   - Add the following files to the project:
     - Systems.vb
     - LoginForm.vb
     - RegistrationForm.vb
     - DashboardForm.vb
     - HostelRegistrationForm.vb
     - UnitRegistrationForm.vb
   - Add references to `System.Data` and `System.Data.SqlClient` if not already included.
   - Update the connection string in the forms if your SQL Server instance differs (default: `Server=localhost;Database=StudentSystem;Integrated Security=True;`).

3. **Run the Application**:
   - Set `Systems.vb` as the startup object or ensure `Sub Main` is the entry point.
   - Build and run the project.

## Usage

- Register a new user via the Registration form.
- Login with credentials.
- From Dashboard, access Hostel and Unit Registration (Unit blocked if fees pending).
- Hostel Registration: Select gender to filter hostels.
- Unit Registration: Select unit; fee added to balance, blocking future registrations until paid.

## Documentation

- Provide screenshots of the source code (e.g., forms in designer view) and UI in action (e.g., running forms).
- Demonstrate validation errors, conditional filtering, and access blocking.

## Notes

- Assumes SQL Server is running locally with integrated security.
- Sample data includes hostels and units.
- Fee balance is updated upon unit registration; in a real system, payment processing would be added.