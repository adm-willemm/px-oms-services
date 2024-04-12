
CREATE PROC [crm].[CRMTeamMember_GetByCrmTeamId]
@TeamId UNIQUEIDENTIFIER
AS
BEGIN
SELECT TM.CRMTeamId, TM.PersonId AS UserId,
	    CONCAT(P.FirstName, ' ', P.Surname) AS UserName,
		P.Department,
		P.IDNumber,
		P.EmployeeNumber,
		P.GenderId
		FROM crm.CRMTeamMember TM
		LEFT JOIN crm.Person P ON TM.PersonId = P.Id
		
		WHERE TM.CRMTeamId = @TeamId
END

