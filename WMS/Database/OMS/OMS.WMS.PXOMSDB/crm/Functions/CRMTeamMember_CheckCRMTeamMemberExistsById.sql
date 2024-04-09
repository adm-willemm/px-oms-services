

CREATE FUNCTION [crm].[CRMTeamMember_CheckCRMTeamMemberExistsById]
(
    @Id VARCHAR(36)
)
RETURNS BIT
AS
BEGIN
    DECLARE @Exists BIT

    -- Check if the given Id exists in the table
    IF EXISTS (SELECT 1 FROM crm.CRMTeamMember WHERE PersonId = @Id)
        SET @Exists = 1
    ELSE
        SET @Exists = 0

    RETURN @Exists
END
