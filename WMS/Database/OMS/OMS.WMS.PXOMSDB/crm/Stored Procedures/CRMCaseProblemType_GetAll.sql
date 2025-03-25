
CREATE PROC [crm].[CRMCaseProblemType_GetAll]
AS
BEGIN
SELECT Id, Code, [Description], SortId FROM [crm].[CRMCaseProblemType]
END
