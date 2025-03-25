
-- =============================================
-- Author:		willem merifield
-- Create date: 2023-06-14 14:31:29.387
-- Description:	convert mapped matrix permissions(CRUD) for ids claims format
-- =============================================
CREATE FUNCTION [dbo].[matrix_permissions] (@requested nvarchar(50))
RETURNS nvarchar(50)
AS
BEGIN
	declare @converted nvarchar(50)=''

	return case 
					when @requested='View' then 'read'
					when @requested='View / Ins' then 'create:read'
					when @requested='View / Edit / Ins' then 'create:read:update'
					when @requested='View / Edit / Ins / Del' then 'create:read:update:delete'
					else '' end
END
