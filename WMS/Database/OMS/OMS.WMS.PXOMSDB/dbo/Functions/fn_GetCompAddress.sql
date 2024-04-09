

-- =============================================
-- Author:		Chad Faurie
-- Create date: 01 Apr 2015
-- Description:	Gets the Addresses
-- =============================================
CREATE FUNCTION [dbo].[fn_GetCompAddress] 
(
	-- Add the parameters for the function here
	@CompanyID uniqueidentifier, 
	@Type varchar(100)
)
RETURNS 
@Address TABLE 
(
	-- Add the column definitions for the TABLE variable here
	Addr_Address1 varchar(200),
	Addr_Address2 varchar(200),	
	Addr_Address3 varchar(200),	
	Addr_Address4 varchar(200),
	Addr_Address5 varchar(200),
	Addr_City varchar(200),
	Addr_State varchar(30),
	Addr_Country varchar(30),
	Addr_PostCode varchar(10),
	Addr_UpdatedDate DateTime,
	addr_SalesRegion varchar(50)
)
AS
BEGIN
	-- Fill the table variable with the rows for your result set
	INSERT INTO @Address
	SELECT A.Line1 Addr_Address1, A.Line2 Addr_Address2, A.Line3 Addr_Address3, A.Line4 Addr_Address4, '' Addr_Address5, A.City Addr_City, P.Description Addr_State, c.Description Addr_Country, a.PostalCode Addr_PostCode, a.Modified Addr_UpdatedDate, r.Description  addr_SalesRegion
	FROM crm.Address A 	
	JOIN crm.Region R on A.RegionId = R.Id
	LEFT JOIN crm.Province P on A.ProvinceId = P.Id
	LEFT JOIN crm.Country C on P.CountryId = C.Id
	Where A.CompanyId = @CompanyID-- and A.AddressTypeId = @Type
			--and A.IsActive = 1
	ORDER BY a.Modified DESC

	IF(NOT EXISTS(SELECT * FROM @Address))
	BEGIN
		INSERT INTO @Address(Addr_Address1)
		VALUES (null)
	END

	RETURN 
END


