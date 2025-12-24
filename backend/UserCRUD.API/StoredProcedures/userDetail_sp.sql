-- 6. Create UserDetails table (linked to Users via foreign key)
IF OBJECT_ID('dbo.UserDetails') IS NOT NULL DROP TABLE dbo.UserDetails;
GO
CREATE TABLE dbo.UserDetails (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL UNIQUE, -- One-to-one relationship with Users
    Phone VARCHAR(20) NULL,
    Address NVARCHAR(200) NULL,
    City NVARCHAR(100) NULL,
    [State] NVARCHAR(100) NULL,
    Country NVARCHAR(100) NULL,
    PostalCode VARCHAR(20) NULL,
    DateOfBirth DATE NULL,
    [Role] VARCHAR(50) DEFAULT 'User',
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NULL,
    
    -- Foreign key constraint
    CONSTRAINT FK_UserDetails_Users FOREIGN KEY (UserId) 
        REFERENCES dbo.Users(Id) ON DELETE CASCADE
);
GO

-- 7. Stored procedure for UserDetails CRUD operations
IF OBJECT_ID('dbo.sp_UserDetails_CRUD') IS NOT NULL DROP PROCEDURE dbo.sp_UserDetails_CRUD;
GO
CREATE PROCEDURE dbo.sp_UserDetails_CRUD
(
    @UserId INT,
    @Phone VARCHAR(20) = NULL,
    @Address NVARCHAR(200) = NULL,
    @City NVARCHAR(100) = NULL,
    @State NVARCHAR(100) = NULL,
    @Country NVARCHAR(100) = NULL,
    @PostalCode VARCHAR(20) = NULL,
    @DateOfBirth DATE = NULL,
    @Role VARCHAR(50) = 'User',
    @action CHAR(1) -- 'I'=Insert, 'U'=Update, 'G'=Get, 'D'=Delete
)
AS
BEGIN
    SET NOCOUNT ON;

    -- GET: Return user details by UserId
    IF(@action = 'G')
    BEGIN
        SELECT 
            ud.Id,
            ud.UserId,
            ud.Phone,
            ud.Address,
            ud.City,
            ud.State,
            ud.Country,
            ud.PostalCode,
            ud.DateOfBirth,
            ud.Role,
            ud.CreatedAt,
            ud.UpdatedAt
        FROM dbo.UserDetails ud
        WHERE ud.UserId = @UserId;
    END

    -- INSERT: Create new user details
    IF(@action = 'I')
    BEGIN
        INSERT INTO dbo.UserDetails (
            UserId, Phone, Address, City, State, 
            Country, PostalCode, DateOfBirth, Role
        )
        VALUES (
            @UserId, @Phone, @Address, @City, @State,
            @Country, @PostalCode, @DateOfBirth, @Role
        );
        
        SELECT SCOPE_IDENTITY() AS NewId;
    END

    -- UPDATE: Update existing user details
    IF(@action = 'U')
    BEGIN
        UPDATE dbo.UserDetails
        SET 
            Phone = ISNULL(@Phone, Phone),
            Address = ISNULL(@Address, Address),
            City = ISNULL(@City, City),
            State = ISNULL(@State, State),
            Country = ISNULL(@Country, Country),
            PostalCode = ISNULL(@PostalCode, PostalCode),
            DateOfBirth = ISNULL(@DateOfBirth, DateOfBirth),
            Role = ISNULL(@Role, Role),
            UpdatedAt = SYSUTCDATETIME()
        WHERE UserId = @UserId;
        
        SELECT @UserId AS UpdatedId;
    END

    -- DELETE: Delete user details
    IF(@action = 'D')
    BEGIN
        DELETE FROM dbo.UserDetails WHERE UserId = @UserId;
        SELECT @UserId AS DeletedId;
    END
END
GO

-- 8. Stored procedure to get user with details (join both tables)
IF OBJECT_ID('dbo.sp_GetUserWithDetails') IS NOT NULL DROP PROCEDURE dbo.sp_GetUserWithDetails;
GO
CREATE PROCEDURE dbo.sp_GetUserWithDetails
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        u.Id AS UserId,
        u.Name,
        u.Email,
        u.CreatedAt AS UserCreatedAt,
        u.UpdatedAt AS UserUpdatedAt,
        ud.Id AS DetailId,
        ud.Phone,
        ud.Address,
        ud.City,
        ud.State,
        ud.Country,
        ud.PostalCode,
        ud.DateOfBirth,
        ud.Role,
        ud.CreatedAt AS DetailCreatedAt,
        ud.UpdatedAt AS DetailUpdatedAt
    FROM dbo.Users u
    LEFT JOIN dbo.UserDetails ud ON u.Id = ud.UserId
    WHERE u.Id = @UserId;
END
GO