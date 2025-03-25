
CREATE PROCEDURE [crm].[CRMCaseNote_GetById]
	@NoteId UNIQUEIDENTIFIER
AS
BEGIN  
	SELECT C.Id NoteId, [Description] Note, C.[Created],
	CONCAT(P.FirstName, ' ', P.Surname) AS CreatedBy
	FROM crm.CRMCaseNote C
	LEFT JOIN crm.Person P ON C.CreatedBy = P.Id
	WHERE C.Id = @NoteId AND C.IsDeleted = 0
END;
