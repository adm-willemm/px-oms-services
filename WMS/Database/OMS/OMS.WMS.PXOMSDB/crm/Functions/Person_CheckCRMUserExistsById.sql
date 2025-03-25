


CREATE FUNCTION [crm].[Person_CheckCRMUserExistsById]
(
    @Id VARCHAR(36)
)
RETURNS BIT
AS
BEGIN
    DECLARE @Exists BIT

    -- Check if the given Id exists in the table
    IF EXISTS (SELECT 1 FROM crm.Person WHERE Id = @Id)
        SET @Exists = 1
    ELSE
        SET @Exists = 0

    RETURN @Exists
END
