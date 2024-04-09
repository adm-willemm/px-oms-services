-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE sp_CreateUserForRole 
	-- Add the parameters for the stored procedure here
	@RoleName nvarchar(100)
	
AS
BEGIN	
	SET NOCOUNT ON;
DECLARE @id varchar(50) = CONVERT(VARCHAR(50), NEWID()),
@UserName nvarchar(100);

--Create the username from the rolename passed in
SELECT @UserName = ('test-' + value)
	FROM STRING_SPLIT(@RoleName, '.', 1)
	WHERE ordinal = 4;

--Insert the user into the database if it is not there
INSERT INTO PX_IDS.dbo.[Users]
           ([Id]
		   ,[UserName]
           ,[NormalizedUserName]
           ,[Email]
           ,[NormalizedEmail]
           ,[EmailConfirmed]
           ,[PasswordHash]
           ,[SecurityStamp]
           ,[ConcurrencyStamp]
           ,[PhoneNumber]
           ,[PhoneNumberConfirmed]
           ,[TwoFactorEnabled]
           ,[LockoutEnd]
           ,[LockoutEnabled]
           ,[AccessFailedCount])
		
	SELECT @id, @UserName,
	UPPER(@UserName) as Normalized,	@UserName + '@ithubalottery.co.za',	UPPER(@UserName + '@ithubalottery.co.za'),	0,	'',	'',	'',	'',	0, 0, null, 0, 0
	WHERE @UserName NOT IN(SELECT UserName FROM PX_IDS.dbo.Users)
	
	--Select on username just added as the ID will change each time this is called
	SET @id = (SELECT Id FROM PX_IDS.dbo.Users
			   WHERE UserName = @UserName)

	--Print out the id for information purposes
	print(@id);
	
	--Insert the user role into the user role table where the user role combination does not exist.
	INSERT INTO PX_IDS.dbo.UserRoles
	(RoleId, UserId)
	SELECT DISTINCT R.Id, @id
	FROM PX_IDS.dbo.Roles R 	
	WHERE R.Name = @RoleName AND (SELECT COUNT(UR.RoleId) FROM PX_IDS.dbo.UserRoles UR WHERE UR.RoleId = R.Id AND UserId = @id) <= 0
	
END
