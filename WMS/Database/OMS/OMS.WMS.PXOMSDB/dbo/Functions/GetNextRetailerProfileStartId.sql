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
		SELECt * FROM (SELECT try_convert(int,[PX_OMS_DEV].[crm].[RetailerProfile].RetailerId) retailerIdInt
		from [PX_OMS_DEV].[crm].[RetailerProfile]) table1 order by retailerIdInt
	SET @previous_Id = 500000;
	OPEN retailer_cursor

	FETCH NEXT FROM retailer_cursor
	into @vendor_id

	WHILE @@FETCH_STATUS = 0
	BEGIN		
		IF try_convert(int, @vendor_id) > try_convert(int, @previous_Id )+ 1
		BEGIN					
			set @result = @previous_Id + 1			
			BREAK;			
		END	
		set @previous_Id = try_convert(int, @vendor_id)
		FETCH NEXT FROM retailer_cursor into @vendor_id
	END
	CLOSE retailer_cursor
	DEALLOCATE retailer_cursor;
	
	return @result;	

END
