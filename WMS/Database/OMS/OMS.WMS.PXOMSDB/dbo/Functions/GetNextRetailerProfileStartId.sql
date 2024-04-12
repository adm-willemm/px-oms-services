
-- =============================================
-- Author:		JDW
-- Create date: 2024-01-10
-- Description:	Gets the next id to use for retailerId in the retailer profile
-- =============================================
CREATE FUNCTION [dbo].[GetNextRetailerProfileStartId]
(	
)
RETURNS int
AS
BEGIN	
	DECLARE @vendor_id int;
	DECLARE @previous_Id int;	
	DECLARE @result int; 
	
	DECLARE retailer_cursor CURSOR FOR
		SELECt * FROM (SELECT try_convert(int,[crm].[RetailerProfile].RetailerId) retailerIdInt
		from [crm].[RetailerProfile]) table1
		WHERE retailerIdInt > 100000
		order by retailerIdInt
	SET @previous_Id = 100000;
	OPEN retailer_cursor

	FETCH NEXT FROM retailer_cursor
	into @vendor_id

	WHILE @@FETCH_STATUS = 0
	BEGIN		
		IF try_convert(int, @vendor_id) > try_convert(int, @previous_Id ) + 1
		BEGIN					
			set @result = @previous_Id + 1;		
			BREAK;			
		END
		ELSE
		 set @result = @vendor_id + 1;
		set @previous_Id = try_convert(int, @vendor_id)
		FETCH NEXT FROM retailer_cursor into @vendor_id
	END
	CLOSE retailer_cursor
	DEALLOCATE retailer_cursor;
	
	return @result;	

END
