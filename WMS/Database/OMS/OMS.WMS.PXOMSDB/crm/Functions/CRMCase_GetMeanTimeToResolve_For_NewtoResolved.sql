
CREATE FUNCTION [crm].[CRMCase_GetMeanTimeToResolve_For_NewtoResolved]
(
    @CaseId UNIQUEIDENTIFIER, 
	@ResolvedDate DATETIME
)
RETURNS DECIMAL(15,2)
AS
BEGIN
    DECLARE @CreatedDate DATETIME

	SELECT @CreatedDate = Created FROM crm.CRMCase
						   WHERE Id = @CaseId 
						   AND IsDeleted = 0

	RETURN DATEDIFF(day, @CreatedDate, @ResolvedDate)
END
