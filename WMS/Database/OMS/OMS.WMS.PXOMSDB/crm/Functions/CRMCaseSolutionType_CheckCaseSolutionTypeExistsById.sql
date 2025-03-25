
CREATE FUNCTION [crm].[CRMCaseSolutionType_CheckCaseSolutionTypeExistsById]
(
    @Id INT
)
RETURNS BIT
AS
BEGIN
    DECLARE @Exists BIT

    -- Check if the given Id exists in the table
    IF EXISTS (SELECT 1 FROM [crm].[CRMCaseSolutionType] WHERE Id = @Id)
        SET @Exists = 1
    ELSE
        SET @Exists = 0

    RETURN @Exists
END
