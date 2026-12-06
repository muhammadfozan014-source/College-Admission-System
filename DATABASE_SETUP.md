# ITM College Database Setup Guide

## Prerequisites
- SQL Server 2012 or higher
- SQL Server Management Studio
- Administrative access to SQL Server

## Step-by-Step Setup

### 1. Open SQL Server Management Studio
- Launch SQL Server Management Studio
- Connect to your SQL Server instance

### 2. Create Database
Copy the entire SQL script from `01_CreateDatabase.sql` into a new query window and execute it.

### 3. Verify Tables
Run this query to verify all tables are created:
\`\`\`sql
USE ITMCollegeDB;
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES;
\`\`\`

### 4. Insert Sample Admin
\`\`\`sql
USE ITMCollegeDB;
INSERT INTO Admin (Username, PasswordHash, Email) 
VALUES ('admin', 'hashed_password', 'admin@itmcollege.com');
\`\`\`

### 5. Backup Database
\`\`\`sql
BACKUP DATABASE ITMCollegeDB 
TO DISK = 'C:\Backups\ITMCollege_Backup.bak';
\`\`\`

## Table Relationships
- Faculty → Department (Foreign Key)
- PreviousEducation → Admission (Foreign Key)
- SportsDetails → Admission (Foreign Key)
- Notification → Student (Foreign Key)

## Important Notes
- Always backup your database before making changes
- Keep development and production databases separate
- Regularly update admin passwords
- Monitor database size and perform maintenance tasks
