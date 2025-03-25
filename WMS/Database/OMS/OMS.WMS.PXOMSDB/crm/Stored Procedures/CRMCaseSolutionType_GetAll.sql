
CREATE PROC [crm].[CRMCaseSolutionType_GetAll]
AS
BEGIN
SELECT Id, Code, [Description], SortId FROM [crm].[CRMCaseSolutionType]
END
