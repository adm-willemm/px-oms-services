
CREATE PROC [crm].[CRMTeam_GetByRegionId]
@RegionId UNIQUEIDENTIFIER 
AS
BEGIN
SELECT Id, [Description] FROM crm.CRMTeam
	   WHERE Id = @RegionId AND  IsDeleted = 0
END
