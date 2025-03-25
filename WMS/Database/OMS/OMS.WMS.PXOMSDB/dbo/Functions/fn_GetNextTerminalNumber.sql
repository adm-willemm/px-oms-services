-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date, ,>
-- Description:	<Description, ,>
-- =============================================
CREATE FUNCTION [dbo].[fn_GetNextTerminalNumber]
(
	-- Add the parameters for the function here
	@RetailerNumber varchar(10)
)
RETURNS varchar(8)
AS
BEGIN
	declare @number int
	declare @returnVal varchar(8)
	declare @currentVal varchar(8)
	
	SELECT top 1 @currentVal = TerminalNumber 
	FROM crm.RetailerTerminal RT
	JOIN crm.RetailerProfile RP on RT.CompanyId = RP.CompanyId
	WHERE RP.RetailerId = @RetailerNumber 
	ORDER BY TerminalNumber DESC

	SELECT @number = try_convert(int, @currentVal) + 1
	FROM crm.RetailerTerminal
	WHERE substring(@currentVal, 1, 8) = @RetailerNumber	

	if(len(@number) < 2)
		begin
			set @returnVal = try_convert(varchar, @RetailerNumber) + '0' + try_convert(varchar(1), @number)
		end
	else
		begin
			set @returnVal = try_convert(varchar, @RetailerNumber) + try_convert(varchar(2), @number)
		end	

	-- Return the result of the function
	if(@returnVal IS NULL)
		set @returnVal = try_convert(varchar, @RetailerNumber) + '01'

	RETURN @returnVal

END
