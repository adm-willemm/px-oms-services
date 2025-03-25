
CREATE PROC [crm].[CRMTeam_GetAll]
AS
BEGIN
SELECT Id, [Description] FROM crm.CRMTeam
	   WHERE IsDeleted = 0
END
