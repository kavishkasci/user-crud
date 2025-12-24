-- Add this to your existing stored procedures file
IF DB_ID('UserCrudDb') IS NULL
    CREATE DATABASE UserCrudDb;
GO

USE UserCrudDb;
GO
-- 9. Stored procedure for user authentication
IF OBJECT_ID('dbo.sp_AuthenticateUser') IS NOT NULL DROP PROCEDURE dbo.sp_AuthenticateUser;
GO
CREATE PROCEDURE dbo.sp_AuthenticateUser
    @Username NVARCHAR(100),
    @Password NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if user exists with matching username/email and password
    -- Note: In production, you should compare hashed passwords!
    SELECT 
        u.Id AS UserId,
        u.Name,
        u.Email,
        u.Username,
        u.CreatedAt AS UserCreatedAt,
        u.UpdatedAt AS UserUpdatedAt,
        ud.Id AS DetailId,
        ud.Phone,
        ud.Address,
        ud.CityId,
        c.Name AS CityName,
        ud.State,
        ud.Country,
        ud.PostalCode,
        ud.DateOfBirth,
        ud.Role,
        ud.CreatedAt AS DetailCreatedAt,
        ud.UpdatedAt AS DetailUpdatedAt
    FROM dbo.Users u
    LEFT JOIN dbo.UserDetails ud ON u.Id = ud.UserId
    LEFT JOIN dbo.Cities c ON ud.CityId = c.Id
    WHERE (u.Username = @Username OR u.Email = @Username)
        AND u.Password = @Password; -- For now plain text - you MUST implement password hashing!
END
GO

-- Add to your existing stored procedures file
IF OBJECT_ID('dbo.sp_GetUserForAuth') IS NOT NULL DROP PROCEDURE dbo.sp_GetUserForAuth;
GO
CREATE PROCEDURE dbo.sp_GetUserForAuth
    @Username NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Get user with password hash/salt and user details
    SELECT 
        u.Id,
        u.Name,
        u.Email,
        u.Username,
        u.PasswordHash,
        u.PasswordSalt,
        u.CreatedAt,
        u.UpdatedAt,
        ud.Id AS DetailId,
        ud.Phone,
        ud.Address,
        ud.CityId,
        c.Name AS CityName,
        ud.State,
        ud.Country,
        ud.PostalCode,
        ud.DateOfBirth,
        ud.Role,
        ud.CreatedAt AS DetailCreatedAt,
        ud.UpdatedAt AS DetailUpdatedAt
    FROM dbo.Users u
    LEFT JOIN dbo.UserDetails ud ON u.Id = ud.UserId
    LEFT JOIN dbo.Cities c ON ud.CityId = c.Id
    WHERE u.Username = @Username OR u.Email = @Username;
END
GO