-- Use your database
CREATE DATABASE PayrollDB;
GOCREATE TABLE Departments (
    DeptID INT IDENTITY PRIMARY KEY,
    DeptName NVARCHAR(100) NOT NULL
);

-- Designations table
CREATE TABLE Designations (
    DesignationID INT IDENTITY PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL
);

-- Employees table
CREATE TABLE Employees (
    EmployeeID INT IDENTITY PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    DOB DATE NOT NULL,
    Email NVARCHAR(150),
    Phone NVARCHAR(20),
    DeptID INT FOREIGN KEY REFERENCES Departments(DeptID),
    DesignationID INT FOREIGN KEY REFERENCES Designations(DesignationID),
    JoiningDate DATE NOT NULL,
    BankAccount NVARCHAR(50)
);

-- SalaryComponents table
CREATE TABLE SalaryComponents (
    ComponentID INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Type NVARCHAR(20) CHECK(Type IN ('Allowance', 'Deduction')) NOT NULL,
    Formula NVARCHAR(200) NULL -- Optional formula or notes
);

-- EmployeeSalaries table
CREATE TABLE EmployeeSalaries (
    SalaryID INT IDENTITY PRIMARY KEY,
    EmployeeID INT FOREIGN KEY REFERENCES Employees(EmployeeID),
    ComponentID INT FOREIGN KEY REFERENCES SalaryComponents(ComponentID),
    Amount DECIMAL(18,2) NOT NULL
);

-- Payrolls table
CREATE TABLE Payrolls (
    PayrollID INT IDENTITY PRIMARY KEY,
    EmployeeID INT FOREIGN KEY REFERENCES Employees(EmployeeID),
    PayrollMonth INT NOT NULL CHECK(PayrollMonth BETWEEN 1 AND 12),
    PayrollYear INT NOT NULL,
    GrossSalary DECIMAL(18,2) NOT NULL,
    TotalDeductions DECIMAL(18,2) NOT NULL,
    NetSalary DECIMAL(18,2) NOT NULL,
    ProcessedDate DATETIME DEFAULT GETDATE()
);

-- Attendance table
CREATE TABLE Attendance (
    AttendanceID INT IDENTITY PRIMARY KEY,
    EmployeeID INT FOREIGN KEY REFERENCES Employees(EmployeeID),
    AttendanceDate DATE NOT NULL,
    Status NVARCHAR(20) CHECK(Status IN ('Present', 'Absent', 'Leave')) NOT NULL
);

-- Leaves table
CREATE TABLE Leaves (
    LeaveID INT IDENTITY PRIMARY KEY,
    EmployeeID INT FOREIGN KEY REFERENCES Employees(EmployeeID),
    FromDate DATE NOT NULL,
    ToDate DATE NOT NULL,
    LeaveType NVARCHAR(50) NOT NULL,
    Status NVARCHAR(20) CHECK(Status IN ('Pending', 'Approved', 'Rejected')) NOT NULL
);

-- Loans table
CREATE TABLE Loans (
    LoanID INT IDENTITY PRIMARY KEY,
    EmployeeID INT FOREIGN KEY REFERENCES Employees(EmployeeID),
    Amount DECIMAL(18,2) NOT NULL,
    EMI DECIMAL(18,2) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    Balance DECIMAL(18,2) NOT NULL
);

-- Users table
CREATE TABLE Users (
    UserID INT IDENTITY PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL,
    Role NVARCHAR(20) CHECK(Role IN ('Administrator', 'HR Manager', 'Finance', 'Employee')) NOT NULL,
    EmployeeID INT NULL FOREIGN KEY REFERENCES Employees(EmployeeID)
);

-- Payslips table
CREATE TABLE Payslips (
    PayslipID INT IDENTITY PRIMARY KEY,
    PayrollID INT FOREIGN KEY REFERENCES Payrolls(PayrollID),
    FilePath NVARCHAR(255) NOT NULL,
    GeneratedDate DATETIME DEFAULT GETDATE()
);

USE PayrollDB;
GO

-- Departments table

-- Sample Data Insertion --

-- Insert Departments
INSERT INTO Departments (DeptName) VALUES
('Human Resources'),
('Finance'),
('Engineering'),
('Sales');

-- Insert Designations
INSERT INTO Designations (Title) VALUES
('HR Manager'),
('Finance Analyst'),
('Software Engineer'),
('Sales Executive');

-- Insert Employees
INSERT INTO Employees (FirstName, LastName, DOB, Email, Phone, DeptID, DesignationID, JoiningDate, BankAccount) VALUES
('Krish', 'Patel', '1990-05-12', 'krish.patel@example.com', '9876543210', 1, 1, '2018-01-15', 'SBIN0000123456'),
('Anita', 'Shah', '1988-11-30', 'anita.shah@example.com', '9123456780', 2, 2, '2019-03-10', 'HDFC0000987654'),
('Ravi', 'Kumar', '1992-07-25', 'ravi.kumar@example.com', '9988776655', 3, 3, '2020-06-20', 'ICIC0000345678'),
('Meena', 'Joshi', '1995-09-05', 'meena.joshi@example.com', '9090909090', 4, 4, '2021-09-01', 'AXIS0000567890');

-- Insert Salary Components
INSERT INTO SalaryComponents (Name, Type, Formula) VALUES
('Basic Pay', 'Allowance', NULL),
('HRA', 'Allowance', 'Basic Pay * 0.4'),
('Conveyance Allowance', 'Allowance', NULL),
('Professional Tax', 'Deduction', NULL),
('Income Tax', 'Deduction', NULL);

-- Insert Employee Salaries
-- For Krish Patel
INSERT INTO EmployeeSalaries (EmployeeID, ComponentID, Amount) VALUES
(1, 1, 30000),  -- Basic Pay
(1, 2, 12000),  -- HRA
(1, 3, 2000),   -- Conveyance
(1, 4, 200),    -- Professional Tax
(1, 5, 5000);   -- Income Tax

-- Insert Users with hashed password = username (hashed with SHA2_256)
-- We will use HASHBYTES function for SHA2_256 hash

-- Helper to generate hash of username:
-- SELECT CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'krishpatel'), 2);

INSERT INTO Users (Username, PasswordHash, Role, EmployeeID) VALUES
('krishpatel', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'krishpatel'), 2), 'Administrator', 1),
('anitashah', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'anitashah'), 2), 'HR Manager', 2),
('ravikumar', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'ravikumar'), 2), 'Finance', 3),
('meenajoshi', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'meenajoshi'), 2), 'Employee', 4);

-- Done.
