
CREATE FUNCTION [crm].[CRMCase_Get_MeanTimeToVerify_For_ResolvedtoClosed]
(
    @CaseId UNIQUEIDENTIFIER, 
	@ClosedDate DATETIME
)
RETURNS DECIMAL(15,2)
AS
BEGIN
    DECLARE @ResolvedDate DATETIME

	SELECT @ResolvedDate = Created FROM crm.CRMCaseStatusChange
						   WHERE CRMCaseId = @CaseId 
						   AND IsDeleted = 0
						   AND CRMCaseStatusId = 4

	RETURN DATEDIFF(day, @ResolvedDate, @ClosedDate)
END


