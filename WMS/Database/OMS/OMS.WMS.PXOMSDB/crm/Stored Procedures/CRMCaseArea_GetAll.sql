
CREATE PROC [crm].[CRMCaseArea_GetAll]
AS
BEGIN
SELECT Id, Code, [Description], SortId FROM [crm].[CRMCaseArea]
END
