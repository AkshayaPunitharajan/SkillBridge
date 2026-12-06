IF DB_ID(N'SkillBridgeDb') IS NULL CREATE DATABASE SkillBridgeDb;
GO
USE SkillBridgeDb;
GO
IF OBJECT_ID('dbo.Users','U') IS NULL
CREATE TABLE dbo.Users(Id int IDENTITY PRIMARY KEY, Name nvarchar(120) NOT NULL, DateOfBirth datetime2 NOT NULL, Email nvarchar(256) NOT NULL UNIQUE, Role nvarchar(20) NOT NULL CHECK(Role IN ('Student','Teacher')), PasswordHash nvarchar(max) NOT NULL);
IF OBJECT_ID('dbo.Categories','U') IS NULL
CREATE TABLE dbo.Categories(Id int IDENTITY PRIMARY KEY, Name nvarchar(80) NOT NULL UNIQUE);
IF OBJECT_ID('dbo.Courses','U') IS NULL
CREATE TABLE dbo.Courses(Id int IDENTITY PRIMARY KEY, Title nvarchar(120) NOT NULL, Description nvarchar(500) NOT NULL, Credits int NOT NULL CHECK(Credits BETWEEN 1 AND 10), CategoryId int NOT NULL REFERENCES dbo.Categories(Id));
GO
IF NOT EXISTS(SELECT 1 FROM dbo.Categories) INSERT dbo.Categories(Name) VALUES ('Technology'),('Design'),('Business');
IF NOT EXISTS(SELECT 1 FROM dbo.Courses) INSERT dbo.Courses(Title,Description,Credits,CategoryId) SELECT v.Title,v.Description,v.Credits,c.Id FROM (VALUES ('Web Development','Build modern web applications',4,'Technology'),('SQL Essentials','Query relational databases',3,'Technology'),('UX Design','Design accessible interfaces',3,'Design'),('Business Strategy','Explore business planning',4,'Business'),('C# Fundamentals','Learn object-oriented programming',4,'Technology'),('Visual Design','Explore typography and layout',2,'Design')) v(Title,Description,Credits,Category) JOIN dbo.Categories c ON c.Name=v.Category;
GO
SELECT * FROM dbo.Categories; SELECT * FROM dbo.Courses;
