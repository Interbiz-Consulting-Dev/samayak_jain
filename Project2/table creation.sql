-- Creating a new database
CREATE DATABASE EmployeeManagement;
USE EmployeeManagement;

-- CREATING REQUIRED TABLES

-- Department Table
CREATE TABLE Department(
	departmentId TINYINT IDENTITY(1,1) PRIMARY KEY,
	departmentName VARCHAR(25) NOT NULl UNIQUE
);

-- Roles Table
CREATE TABLE Roles(
	roleId TINYINT IDENTITY(1,1) PRIMARY KEY,
	roleName VARCHAR(25) NOT NULl UNIQUE
);

-- Employee Table
CREATE TABLE Employee(
	employeeId SMALLINT IDENTITY(101,1) PRIMARY KEY,
	firstName VARCHAR(25) NOT NULL,
	lastName VARCHAR(25) NOT NULL,
	departmentId TINYINT NOT NULL,
	roleId TINYINT NOT NULL,
	hireDate DATE NOT NULL DEFAULT CONVERT(DATE, GetDATE()),
	FOREIGN KEY (departmentId) REFERENCES Department(departmentId) ON DELETE NO ACTION,
	FOREIGN KEY (roleId) REFERENCES Roles(roleId) ON DELETE NO ACTION
);

-- Project Table
CREATE TABLE Project(
	projectId SMALLINT IDENTITY(1001,1) PRIMARY KEY,
	projectName VARCHAR(25) NOT NULl,
	projectStatus VARCHAR(10) NOT NULL,
	startDate DATE NOT NULL,
	expectedCompletionDate DATE NOT NULL
);

-- EmployeeProject Table
CREATE TABLE EmployeeProject(  
	employeeId SMALLINT,
	projectId SMALLINT,
	roleInProject VARCHAR(25) NOT NULL,
	PRIMARY KEY(employeeId, projectId),
	FOREIGN KEY (employeeId) REFERENCES Employee(employeeId) ON DELETE CASCADE,
	FOREIGN KEY (projectId) REFERENCES Project(projectId) ON DELETE CASCADE
);

-- Attendance Table
CREATE TABLE Attendance(
	employeeId SMALLINT,
	attendanceDate DATE DEFAULT CONVERT(DATE, GetDATE()),
	checkInTime TIME DEFAULT (FORMAT(CURRENT_TIMESTAMP, 'HH:mm')),
	checkOutTime TIME NOT NULL DEFAULT (FORMAT(CURRENT_TIMESTAMP, 'HH:mm')),
	attendanceStatus VARCHAR(10) NOT NULL,
	PRIMARY KEY(employeeId,attendanceDate),
	FOREIGN KEY (employeeId) REFERENCES Employee(employeeId),
	CHECK(checkOutTime>checkInTime)
);

-- Payroll Table
CREATE TABLE Payroll(
	employeeId SMALLINT,
	baseSalary DECIMAL(10, 2) NOT NULL CHECK(baseSalary>=0),
	bonuses DECIMAL(10, 2) NOT NULL,
	deductions DECIMAL(10, 2) NOT NULL,
	netPay DECIMAL(10, 2) NOT NULL,
	salaryMonth DATE NOT NULL,
	PRIMARY KEY(employeeId, salaryMonth),
	FOREIGN KEY (employeeId) REFERENCES Employee(employeeId)
);