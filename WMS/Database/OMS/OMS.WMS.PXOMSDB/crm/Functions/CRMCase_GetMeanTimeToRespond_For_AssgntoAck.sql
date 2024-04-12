
CREATE FUNCTION [crm].[CRMCase_GetMeanTimeToRespond_For_AssgntoAck]
(
    @CaseId UNIQUEIDENTIFIER, 
	@AcknowledgedDate DATETIME
)
RETURNS DECIMAL(15,2)
AS
BEGIN
    DECLARE @AssignedDate DATETIME, @Mttre DECIMAL(15,2)

	SELECT @AssignedDate = Created FROM crm.CRMCaseStatusChange
						   WHERE CRMCaseId = @CaseId 
						   AND IsDeleted = 0
						   AND CRMCaseStatusId = 2

	RETURN DATEDIFF(day, @AssignedDate, @AcknowledgedDate)
END
