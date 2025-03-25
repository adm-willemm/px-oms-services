
CREATE PROC [crm].[CRMCaseSource_GetAll]
AS
BEGIN
SELECT Id, Code, [Description], SortId FROM [crm].[CRMCaseSource]
END
