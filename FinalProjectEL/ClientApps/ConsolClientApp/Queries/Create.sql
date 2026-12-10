CREATE DATABASE CFDB;
GO

USE CFDB;
GO

CREATE TABLE Areas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    AreaName NVARCHAR(50) NOT NULL
);

CREATE TABLE FitnessLevels (
    Id INT PRIMARY KEY IDENTITY(1,1),
    LevelName NVARCHAR(50) NOT NULL,
    LevelRank INT NOT NULL
);

CREATE TABLE TargetUnits (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UnitName NVARCHAR(100) NOT NULL,
    RequiredRank INT NOT NULL
);

CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    Password NVARCHAR(255) NOT NULL,
    PhoneNumber NVARCHAR(20) NOT NULL,
    City NVARCHAR(50) NOT NULL,
    AreaId INT NOT NULL,
    BirthDate DATE NOT NULL,
    FOREIGN KEY (AreaId) REFERENCES Areas(Id)
);

CREATE TABLE Coaches (
    UserId INT PRIMARY KEY,
    ExperienceYears INT NOT NULL,
    Bio NVARCHAR(MAX),
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);

CREATE TABLE Trainees (
    UserId INT PRIMARY KEY,
    LevelId INT NOT NULL,
    TargetId INT NOT NULL,
    HasExperience BIT NOT NULL DEFAULT 0,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (LevelId) REFERENCES FitnessLevels(Id),
    FOREIGN KEY (TargetId) REFERENCES TargetUnits(Id)
);

CREATE TABLE TrainingGroups (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CoachId INT NOT NULL,
    GroupName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(MAX),
    AreaId INT NOT NULL,
    City NVARCHAR(50) NOT NULL,
    Place NVARCHAR(150) NOT NULL,
    Price DECIMAL(10, 2) NOT NULL,
    MinAge INT NOT NULL,
    MaxAge INT NOT NULL,
    TargetId INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    FOREIGN KEY (CoachId) REFERENCES Coaches(UserId),
    FOREIGN KEY (AreaId) REFERENCES Areas(Id),
    FOREIGN KEY (TargetId) REFERENCES FitnessLevels(Id)
);

CREATE TABLE GroupRegistrations (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TraineeId INT NOT NULL,
    GroupId INT NOT NULL,
    RegistrationDate DATETIME DEFAULT GETDATE(),
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active', -- "Active", "Cancelled", "Waiting"
    FOREIGN KEY (TraineeId) REFERENCES Trainees(UserId),
    FOREIGN KEY (GroupId) REFERENCES TrainingGroups(Id)
);

CREATE TABLE Notifications (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TraineeId INT NOT NULL,
    GroupId INT NOT NULL,
    Title NVARCHAR(100) NOT NULL,
    Message NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    IsRead BIT NOT NULL DEFAULT 0,
    FOREIGN KEY (TraineeId) REFERENCES Trainees(UserId),
    FOREIGN KEY (GroupId) REFERENCES TrainingGroups(Id)
);
GO