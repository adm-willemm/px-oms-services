
-- [crm].[CRMCaseNote_GetByCaseId] '6958433e-f36b-1410-86c5-009f302a92a7'
CREATE PROCEDURE [crm].[CRMCaseNote_GetByCaseId]
	@CaseId UNIQUEIDENTIFIER
AS
BEGIN  
	SELECT C.Id NoteId, [Description] Note, CAST(C.[Created] AS datetime) as Created,
	CONCAT(P.FirstName, ' ', P.Surname) AS CreatedBy
	FROM crm.CRMCaseNote C
	LEFT JOIN crm.Person P ON C.CreatedBy = P.Id
	WHERE C.CRMCaseId = @CaseId AND C.IsDeleted = 0
END;
