# Drivers and Vehicles License Department (DVLD)

A desktop application developed using **.NET Framework** that automates the core operations of a drivers and vehicles license department, with a strong focus on data validation, business rules enforcement, and system integrity.

## Overview
DVLD is designed to manage the complete lifecycle of issuing and managing driving licenses.  
The system ensures that all legal, financial, and procedural constraints are strictly enforced through both application-level logic and database-level validation.

## Core Functionalities

### Person Management
- Add new persons with **mandatory validation for all required fields**
- Prevent duplicate records by enforcing **unique national number validation**
- Database-level checks to ensure data integrity using SQL queries
- Edit persons informations
  
### Driving License Application
- Create a driving license request for an existing person
- Each request must go through **three mandatory tests**:
  1. written Test  
  2. vision Test  
  3. street Test

- Tests must be completed **sequentially**
- A test cannot be taken unless the previous test is successfully completed
- Each test has an associated fee
- Additional fees are required in case of test failure

### License Issuance
- Upon passing all required tests and issue the driving license :
  - The license is activated in the system
  - The person is automatically registered as a **driver** in the database

### License Management
- Upgrade local driving licenses to **international licenses**
- License renewal
- Issue replacement licenses:
  - Lost license
  - Damaged license

All operations follow predefined business rules to prevent invalid or illegal system states.

## Architecture
The application follows a **3-Tier Architecture**:
- **Presentation Layer**: Desktop User Interface
- **Business Logic Layer**: Business rules, validations, and workflows
- **Data Access Layer**: SQL Server interaction using ADO.NET

This separation ensures maintainability, scalability, and clear responsibility boundaries.

## Technologies Used
- C#
- .NET Framework
- ADO.NET
- SQL Server
- 3-Tier Architecture
- Object-Oriented Programming (OOP)
- Data Structures
- Visual Studio

## Data Integrity & Validation
- Mandatory field validation at the application level
- Unique constraints enforced through database queries
- Controlled workflow to ensure correct process execution
- Financial rules applied consistently across all transactions

## Purpose
This project demonstrates:
- Strong understanding of backend business logic implementation
- Ability to design and enforce complex workflows
- Practical use of layered architecture
- Secure and structured database interaction using ADO.NET
  
## Future Improvements
- Migrate to ASP.NET Core Web API
- Implement Entity Framework Core
- Add role-based authentication

## Author
Ahmed Al_Kaleh  
4th Year Information Engineering Student
