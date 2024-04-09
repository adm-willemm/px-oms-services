
CREATE FUNCTION [crm].[CRMCaseProblemType_CheckCaseProblemTypeExistsById]
(
    @Id INT
)
RETURNS BIT
AS
BEGIN
    DECLARE @Exists BIT

    -- Check if the given Id exists in the table
    IF EXISTS (SELECT 1 FROM [crm].[CRMCaseProblemType] WHERE Id = @Id)
        SET @Exists = 1
    ELSE
        SET @Exists = 0

    RETURN @Exists
END
