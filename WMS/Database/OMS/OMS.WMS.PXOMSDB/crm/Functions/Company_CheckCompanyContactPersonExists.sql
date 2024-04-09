
CREATE FUNCTION [crm].[Company_CheckCompanyContactPersonExists]
(
    @CompanyId VARCHAR(36), -- Change the data type according to your actual column type
	@ContactId VARCHAR(36)
)
RETURNS BIT
AS
BEGIN
    DECLARE @Exists BIT

    -- Check if the given Id exists in the table
    IF EXISTS (SELECT 1 FROM crm.CompanyContactPerson 
	WHERE CompanyId = @CompanyId 
	AND PersonId = @ContactId)
        SET @Exists = 1
    ELSE
        SET @Exists = 0

    RETURN @Exists
END
