
CREATE PROC [crm].[CRMCaseWorkflowState_GetAll]
AS
BEGIN
SELECT Id, Code, [Description], SortId FROM [crm].[CRMCaseWorkflowState]
END
