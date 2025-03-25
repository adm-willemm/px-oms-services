
CREATE PROC [crm].[CRMCaseType_GetAll]
AS
BEGIN
SELECT Id, Code, [Description], SortId FROM [crm].[CRMCaseType]
END
