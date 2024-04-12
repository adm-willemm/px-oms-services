
CREATE FUNCTION [crm].[Company_CheckCompanyExistsById]
(
    @Id VARCHAR(36) -- Change the data type according to your actual column type
)
RETURNS BIT
AS
BEGIN
    DECLARE @Exists BIT

    -- Check if the given Id exists in the table
    IF EXISTS (SELECT 1 FROM crm.Company WHERE Id = @Id AND IsDeleted = 0)
        SET @Exists = 1
    ELSE
        SET @Exists = 0

    RETURN @Exists
END
