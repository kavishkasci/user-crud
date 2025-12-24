-- 1. Create database (if not exists)
IF DB_ID('UserCrudDb') IS NULL
    CREATE DATABASE UserCrudDb;
GO

USE UserCrudDb;
GO

-- 2. Create Users table
IF OBJECT_ID('dbo.Users') IS NOT NULL DROP TABLE dbo.Users;
CREATE TABLE dbo.Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(200) NOT NULL UNIQUE,
    PasswordHash VARBINARY(MAX) NOT NULL,
    PasswordSalt VARBINARY(MAX) NOT NULL,
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NULL
);
GO

-- 3. Multi-action SP for Insert / Update / Delete
IF OBJECT_ID('dbo.sp_User_CRUD') IS NOT NULL DROP PROCEDURE dbo.sp_User_CRUD;
GO
CREATE PROCEDURE dbo.sp_User_CRUD
(
    @Id INT = NULL,
    @Name VARCHAR(100) = NULL,
    @Email VARCHAR(200) = NULL,
    @PasswordHash VARBINARY(MAX) = NULL,
    @PasswordSalt VARBINARY(MAX) = NULL,
    @action CHAR(1)
)
AS
BEGIN
    SET NOCOUNT ON;

    IF(@action = 'I')
    BEGIN
        INSERT INTO dbo.Users (Name, Email, PasswordHash, PasswordSalt)
        VALUES (@Name, @Email, @PasswordHash, @PasswordSalt);
        SELECT SCOPE_IDENTITY() AS NewId;
    END

    IF(@action = 'U')
    BEGIN
        UPDATE dbo.Users
        SET Name = @Name,
            Email = @Email,
            PasswordHash = @PasswordHash,
            PasswordSalt = @PasswordSalt,
            UpdatedAt = SYSUTCDATETIME()
        WHERE Id = @Id;
        SELECT @Id AS UpdatedId;
    END

    IF(@action = 'D')
    BEGIN
        DELETE FROM dbo.Users WHERE Id = @Id;
        SELECT @Id AS DeletedId;
    END
END
GO

-- 4. Stored procedure to get all users (without password fields)
IF OBJECT_ID('dbo.sp_GetUsers') IS NOT NULL DROP PROCEDURE dbo.sp_GetUsers;
GO
CREATE PROCEDURE dbo.sp_GetUsers
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Name, Email, CreatedAt, UpdatedAt FROM dbo.Users ORDER BY Id;
END
GO

-- 5. Stored procedure to get a single user (includes hash/salt for update if needed)
IF OBJECT_ID('dbo.sp_GetUserById') IS NOT NULL DROP PROCEDURE dbo.sp_GetUserById;
GO
CREATE PROCEDURE dbo.sp_GetUserById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Name, Email, PasswordHash, PasswordSalt, CreatedAt, UpdatedAt FROM dbo.Users WHERE Id = @Id;
END
GO
