
CREATE FUNCTION [crm].[CRMTeam_CheckCRMTeamExistsById]
(
    @Id VARCHAR(36)
)
RETURNS BIT
AS
BEGIN
    DECLARE @Exists BIT

    -- Check if the given Id exists in the table
    IF EXISTS (SELECT 1 FROM crm.CRMTeam WHERE Id = @Id AND IsDeleted = 0)
        SET @Exists = 1
    ELSE
        SET @Exists = 0

    RETURN @Exists
END
