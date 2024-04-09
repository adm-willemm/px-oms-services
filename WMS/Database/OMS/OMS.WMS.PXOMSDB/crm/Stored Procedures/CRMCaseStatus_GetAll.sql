
CREATE PROC [crm].[CRMCaseStatus_GetAll]
AS
BEGIN
SELECT Id, Code, [Description], SortId FROM crm.CRMCaseStatus
END


