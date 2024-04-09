
CREATE PROC [crm].[CRMCasePriority_GetAll]
AS
BEGIN
SELECT Id, Code, [Description], SortId FROM crm.CRMCasePriority
END

