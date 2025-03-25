
CREATE FUNCTION [crm].[Company_CheckCompanyAddressExists]
(
    @CompanyId VARCHAR(36), -- Change the data type according to your actual column type
	@AddressId VARCHAR(36)
)
RETURNS BIT
AS
BEGIN
    DECLARE @Exists BIT

    -- Check if the given Id exists in the table
    IF EXISTS (SELECT 1 FROM crm.CompanyAddress 
	WHERE CompanyId = @CompanyId 
	AND AddressId = @AddressId)
        SET @Exists = 1
    ELSE
        SET @Exists = 0

    RETURN @Exists
END
