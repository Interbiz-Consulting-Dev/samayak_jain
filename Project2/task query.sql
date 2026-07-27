USE EmployeeManagement;

-- Task 1
SELECT e.employeeId, e.firstName+' '+e.lastName AS employeeName,
	COUNT(p.projectId) AS ongoingProjects,
	 STRING_AGG(p.projectName, ', ') AS projectNames
FROM Employee e
JOIN EmployeeProject ep
	ON e.emPloyeeId = ep.employeeId
JOIN Project p
	ON ep.projectId = p.projectId
WHERE p.projectStatus='Ongoing'
GROUP BY e.employeeId, e.firstName, e.lastname
HAVING COUNT(p.projectId)>3;

-- Task 2
SELECT e.employeeId, e.firstName+' '+e.lastName AS employeeName,
	COUNT(*) AS totalAbsents,
	STRING_AGG(CONVERT(VARCHAR(20), a.attendanceDate, 23), ', ') 
FROM Employee e
JOIN Attendance a
	ON e.employeeId=a.employeeId
WHERE a.attendanceStatus='Absent'
AND a.attendanceDate BETWEEN '2026-06-01' AND '2026-06-30'
GROUP BY e.employeeId, e .firstName, e.lastname
HAVING COUNT(*)>3;

-- Task 3
SELECT d.departmentName, 
	SUM(p.netPay) AS totalSalary,
	CONVERT(DECIMAL(10,2), ROUND(AVG(p.netPay),2)) AS averageSalary
FROM Department d
JOIN Employee e
	ON d.departmentId=e.departmentId
JOIN Payroll p
	ON e.employeeId=p.employeeId
GROUP BY d.departmentName
ORDER BY d.departmentName;

-- Task 4
SELECT e.employeeId, e.firstName+' '+e.lastName AS employeeName,
	d.departmentName, r.roleName
FROM Employee e
JOIN Department d
	ON e.departmentId=d.departmentId
JOIN Roles r
	ON e.roleId=r.roleId
LEFT JOIN EmployeeProject ep
	ON e.employeeId=ep.employeeId
WHERE ep.employeeId IS NULL
ORDER BY e.employeeId;

-- Task 5
SELECT e.employeeId, e.firstName+' '+e.lastName AS employeeName,
	ep.roleInProject
FROM Employee e
JOIN EmployeeProject ep
	ON e.employeeId=ep.employeeId
JOIN Project p
	ON ep.projectId=p.projectId
WHERE p.projectName='Tech Upgrade' AND p.projectStatus='Ongoing'
ORDER BY e.employeeId;

-- Task 6
SELECT e.employeeId, e.firstName+' '+e.lastName AS employeeName,
	CONVERT(DECIMAL(5,2), (pr.netPay*100/pr.baseSalary)) AS netPayPercentage
FROM Employee e
JOIN Payroll pr
	ON e.employeeId=pr.employeeId
WHERE pr.netPay<(0.60 * pr.baseSalary) AND pr.salaryMonth='2026-06-01'
ORDER BY netPayPercentage;

-- Task 7
SELECT e.employeeId, e.firstName+' '+e.lastName AS employeeName,
	d.departmentName, e.hireDate
FROM Employee e
JOIN Department d
	ON e.departmentId=d.departmentId
JOIN(
	SELECT departmentId, MIN(hireDate) AS earliestHireDate
	FROM Employee
	GROUP BY departmentId
) AS deptHire
	ON e.departmentId=deptHire.departmentId
	AND e.hireDate=deptHire.earliestHireDate
ORDER BY d.departmentName;

-- Task 8
SELECT e.employeeId, e.firstName+' '+e.lastName AS employeeName,
	a.attendanceDate,
	CAST(DATEDIFF(MINUTE, a.checkInTime, a.checkOutTime)/60 AS DECIMAL(5,2)) AS totalHours
FROM Employee e
JOIN Attendance a
	ON e.employeeId=a.employeeId
WHERE DATEDIFF(MINUTE, a.checkInTime, a.checkOutTime) > 600
	AND a.attendanceDate BETWEEN '2026-06-01' AND '2026-06-30'
ORDER BY a.attendanceDate, e.employeeId;

-- Task 9
SELECT e.employeeId, e.firstName+' '+e.lastName AS employeeName,
	d.departmentName
FROM Employee e
JOIN Department d
	ON e.departmentId=d.departmentId
JOIN Roles r
	ON e.roleId=r.roleId
WHERE r.roleName='Manager'
ORDER BY d.departmentName;

-- Task 10

-- Records before update
SELECT e.employeeId, e.firstName+' '+e.lastName AS employeeName,
	e.hireDate, pr.baseSalary
FROM Employee e
JOIN Payroll pr
	ON e.employeeId=pr.employeeId
WHERE e.hireDate<'2020-01-01'
ORDER BY e.hireDate;

-- Updation
UPDATE pr
SET pr.baseSalary = pr.baseSalary*1.10
FROM Payroll pr
JOIN Employee e
	ON pr.employeeId=e.employeeId
WHERE e.hireDate<'2020-01-01';

-- Records after update
SELECT e.employeeId, e.firstName+' '+e.lastName AS employeeName,
	e.hireDate, pr.baseSalary
FROM Employee e
JOIN Payroll pr
	ON e.employeeId=pr.employeeId
WHERE e.hireDate<'2020-01-01'
ORDER BY e.hireDate;


-- ADDITIONAL TASKS

-- Employee Experience Report
SELECT d.departmentName,
    SUM(DATEDIFF(YEAR, e.hireDate, GETDATE())) AS totalExperienceInYears,
    CAST(AVG(DATEDIFF(YEAR, e.hireDate, GETDATE()) * 1.0) AS DECIMAL(5,2)) AS averageExperienceInYears
FROM Department d
JOIN Employee e
    ON d.departmentId = e.departmentId
GROUP BY d.departmentName
ORDER BY d.departmentName;

-- Project Status Overview
SELECT projectStatus, COUNT(projectId) AS totalProjects
FROM Project
GROUP BY projectStatus
ORDER BY totalProjects;

-- Late Check-In Report
SELECT e.employeeId, e.firstName + ' ' + e.lastName AS employeeName,
    COUNT(*) AS totalLateCheckIns,
    STRING_AGG(CONVERT(VARCHAR(10), a.attendanceDate, 23), ', ') AS lateDates
FROM Employee e
JOIN Attendance a
    ON e.employeeId = a.employeeId
WHERE a.checkInTime > '09:00:00'
	AND a.attendanceDate BETWEEN '2026-06-01' AND '2026-06-30'
GROUP BY e.employeeId, e.firstName, e.lastName
HAVING COUNT(*) > 5
ORDER BY totalLateCheckIns DESC;

-- Inactive Employees
SELECT e.employeeId, e.firstName + ' ' + e.lastName AS employeeName,
    d.departmentName
FROM Employee e
JOIN Department d
    ON e.departmentId = d.departmentId
LEFT JOIN Attendance a
    ON e.employeeId = a.employeeId
    AND a.attendanceDate >= DATEADD(MONTH, -3, GETDATE())
WHERE a.employeeId IS NULL
ORDER BY e.employeeId;

-- Employee Role Statistics
SELECT r.roleName,
    COUNT(e.employeeId) AS totalEmployees
FROM Roles r
LEFT JOIN Employee e
    ON r.roleId = e.roleId
GROUP BY r.roleName
ORDER BY r.roleName;

-- Overdue Projects
SELECT projectId, projectName, projectStatus,
    expectedCompletionDate,
    DATEDIFF(DAY, expectedCompletionDate, GETDATE()) AS overdueDays
FROM Project
WHERE expectedCompletionDate < GETDATE()
  AND projectStatus != 'Completed'
ORDER BY overdueDays DESC;

-- Employee Attendance Patterns
SELECT e.employeeId, e.firstName + ' ' + e.lastName AS employeeName,
    CAST((COUNT(CASE WHEN a.attendanceStatus = 'Present' THEN 1 END) * 100.0)/ COUNT(*)
        AS DECIMAL(5,2)) AS attendancePercentage
FROM Employee e
JOIN Attendance a
    ON e.employeeId = a.employeeId
WHERE a.attendanceDate BETWEEN '2026-06-01' AND '2026-06-30'
GROUP BY e.employeeId, e.firstName, e.lastName
HAVING (COUNT(CASE WHEN a.attendanceStatus = 'Present' THEN 1 END) * 100.0)/ COUNT(*) > 90
ORDER BY attendancePercentage DESC, employeeName;

-- Highest Paid Employees
SELECT TOP 5 e.employeeId, e.firstName + ' ' + e.lastName AS employeeName,
    d.departmentName, r.roleName,pr.netPay
FROM Employee e
JOIN Department d
    ON e.departmentId = d.departmentId
JOIN Roles r
    ON e.roleId = r.roleId
JOIN Payroll pr
    ON e.employeeId = pr.employeeId
WHERE pr.salaryMonth = '2026-06-01'
ORDER BY pr.netPay DESC;

-- Cross-Department Projects
SELECT p.projectId, p.projectName,
    COUNT(DISTINCT e.departmentId) AS departmentCount
FROM Project p
JOIN EmployeeProject ep
    ON p.projectId = ep.projectId
JOIN Employee e
    ON ep.employeeId = e.employeeId
GROUP BY p.projectId, p.projectName
HAVING COUNT(DISTINCT e.departmentId) > 3
ORDER BY departmentCount DESC, p.projectName;