
CREATE FUNCTION [crm].[CRMCase_GetMeanTimeToClose_For_NewtoClosed]
(
    @CaseId UNIQUEIDENTIFIER, 
	@ClosedDate DATETIME
)
RETURNS DECIMAL(15,2)
AS
BEGIN
    DECLARE @CreatedDate DATETIME

	SELECT @CreatedDate = Created FROM crm.CRMCase
						   WHERE Id = @CaseId 
						   AND IsDeleted = 0

	RETURN DATEDIFF(day, @CreatedDate, @ClosedDate)
END
