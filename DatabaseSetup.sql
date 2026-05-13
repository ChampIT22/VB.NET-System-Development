-- Create Database
CREATE DATABASE StudentSystem;
GO

USE StudentSystem;
GO

-- Create Tables
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    Password NVARCHAR(50) NOT NULL,
    Role NVARCHAR(20) NOT NULL
);

CREATE TABLE Students (
    StudentID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    Name NVARCHAR(100) NOT NULL,
    Age INT NOT NULL,
    Gender NVARCHAR(10) NOT NULL,
    County NVARCHAR(50) NOT NULL,
    Ward NVARCHAR(50) NOT NULL,
    FeeBalance DECIMAL(10,2) DEFAULT 0
);

CREATE TABLE Hostels (
    HostelID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Gender NVARCHAR(10) NOT NULL,
    Capacity INT NOT NULL
);

CREATE TABLE HostelRegistrations (
    RegistrationID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT FOREIGN KEY REFERENCES Students(StudentID),
    HostelID INT FOREIGN KEY REFERENCES Hostels(HostelID),
    DateRegistered DATETIME DEFAULT GETDATE()
);

CREATE TABLE Units (
    UnitID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Fee DECIMAL(10,2) NOT NULL
);

CREATE TABLE UnitRegistrations (
    RegistrationID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT FOREIGN KEY REFERENCES Students(StudentID),
    UnitID INT FOREIGN KEY REFERENCES Units(UnitID),
    DateRegistered DATETIME DEFAULT GETDATE()
);

-- Insert Sample Data
INSERT INTO Hostels (Name, Gender, Capacity) VALUES
('Hostel A', 'Male', 100),
('Hostel B', 'Female', 100),
('Hostel C', 'Male', 50);

INSERT INTO Units (Name, Fee) VALUES
('Mathematics', 500.00),
('Physics', 600.00),
('Chemistry', 550.00);