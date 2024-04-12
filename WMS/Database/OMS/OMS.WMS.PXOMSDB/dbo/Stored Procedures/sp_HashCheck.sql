-- =============================================
-- Author:		Chad Faurie
-- Create date: 01 Apr 2015
-- Description:	Creates Hashes based on a table name
-- =============================================
CREATE PROCEDURE [dbo].[sp_HashCheck] 
	-- Add the parameters for the stored procedure here
	@TableName varchar(100)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @ColName varchar(max),
			@SQL	nvarchar(max),
			@SQL2	nvarchar(max) = ' , '

	SET @SQL = 'SELECT BINARY_CHECKSUM( '' '' + '

	DECLARE colCurs CURSOR FAST_FORWARD FOR
		SELECT COLUMN_NAME
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = @TableName

	OPEN colCurs

	FETCH NEXT FROM colCurs INTO @ColName

	WHILE @@FETCH_STATUS = 0
	BEGIN

		SET @SQL = @SQL + 'isnull(cast([' + @ColName + '] as varchar(100)), '' '') + '

		if(@ColName = 'ID')
		BEGIN
			SET @SQL2 = @SQL2 + @ColName + ', '
		END

		FETCH NEXT FROM colCurs INTO @ColName
	END

	CLOSE colCurs
	DEALLOCATE colCurs

	SET @SQL = SUBSTRING(@SQL, 0, LEN(@SQL)-1)
	SET @SQL2 = SUBSTRING(@SQL2, 0, LEN(@SQL2))

	SET @SQL = @SQL + ') AS Hash ' + @SQL2 + ' FROM ' + @TableName

	PRINT @SQL

	PRINT LEN(@SQL)

	exec sp_executesql @SQL
END
