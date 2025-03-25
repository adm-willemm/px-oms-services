
-- [crm].[CRMCase_GetById] '6958433e-f36b-1410-86c5-009f302a92a7'
CREATE PROCEDURE [crm].[CRMCase_GetById]
    @CaseId VARCHAR(36)
AS
BEGIN
    SET NOCOUNT ON;

	SELECT
	C.[Id],
	[CRMCaseTypeId] CaseTypeId, 
	CT.[Description] CaseType,

	[CRMCaseStatusId] CaseStatusId, 
	CS.[Description] CaseStatus,

	[CRMCasePriorityId] CasePriorityId, 
	CP.[Description] CasePriority,

	[CRMCaseAreaId] CaseAreaId, 
	CA.[Description] CaseArea,

	[CRMCaseSourceId] CaseSourceId,
	CSO.[Description] CaseSource,

	[CRMCaseProblemTypeId] CaseProblemTypeId, 
	CP.[Description] CaseProblemType,

	[CRMCaseSolutionTypeId] CaseSolutionTypeId, 
	CST.[Description] CaseSolutionType,

	[CRMCaseWorkflowStateId] CaseWorkflowStateId, 
	[CRMCaseProblemTypeOther] CaseProblemTypeOther,
	[CRMCaseSolutionTypeOther] CaseSolutionTypeOther,

	--Contact Person Details
	[CompanyContactPersonId], 
	G.[Description] ContactGender,
	T.[Description] ContactTitle,
	P.[FirstName] ContactFirstName,
	P.[OtherName] contactOtherName,
	P.[Surname] contactSurname,
	D.[Description] contactDesignation,

	--Retailer
	C.[CompanyId], 
	COMP.[RetailerName] CompanyName,
	COMP.TradingAs,

	--Retailer Location
	[CompanyAddressId], 
	CAD.Line1,
	CAD.Line2,
	CAD.Line3,
	CAD.Line4,
	CAD.City,
	CAD.PostalCode,
	CAD.RegionId,
	RE.[Description] Region,
	CO.[Description] Country,

	--CRM Team
	CRT.[Description] AssignedTeam,

	--CRM Person
	PER.FirstName AssignedPerson,

	C.[ReferenceNo],
	C.[CustReferenceNo], 
	C.[Description], 
	C.[ProblemDetail],
	C.[ReferenceCRMCaseId], 
	C.[CurrentStatusId],
	CAST(C.[Created] AS datetime) as Created, 
	CONCAT(P.FirstName, ' ', P.Surname) AS CreatedBy

	INTO #CrmCaseOutputEvaluatedModel
	FROM crm.CRMCase C

	--Case Details
	LEFT JOIN [crm].[CRMCaseType] CT ON C.[CRMCaseTypeId] = CT.Id
	LEFT JOIN [crm].[CRMCaseStatus] CS ON C.[CRMCaseStatusId] = CS.Id
	LEFT JOIN [crm].[CRMCasePriority] CP ON C.[CRMCasePriorityId] = CP.Id
	LEFT JOIN [crm].[CRMCaseArea] CA ON C.[CRMCaseStatusId] = CA.Id
	LEFT JOIN [crm].[CRMCaseSource] CSO ON C.[CRMCaseSourceId] = CSO.Id
	LEFT JOIN [crm].[CRMCaseProblemType] CPT ON C.[CRMCaseProblemTypeId] = CPT.Id
	LEFT JOIN [crm].[CRMCaseSolutionType] CST ON C.[CRMCaseSolutionTypeId] = CST.Id

	--Company Contact Person
	LEFT JOIN [crm].[Person] P ON C.[CompanyContactPersonId] = P.Id
	LEFT JOIN [crm].[Gender] G ON P.[GenderId] = G.Id
	LEFT JOIN [crm].[Title] T ON P.[TitleId] = T.Id
	LEFT JOIN [crm].[Designation] D ON P.[DesignationId] = D.Id

	--CRM Team
	LEFT JOIN [crm].[CRMCaseAssignedToTeam] AssignedTeam ON C.Id = AssignedTeam.CRMCaseId 
	LEFT JOIN [crm].[CRMTeam] CRT ON AssignedTeam.CRMTeamId = CRT.Id

	--CRM Person
	LEFT JOIN [crm].[CRMCaseAssignedToUser] AssignedUser ON C.Id = AssignedUser.CRMCaseId 
	LEFT JOIN [crm].[Person] PER ON AssignedUser.PersonId = PER.Id

	--Retailer 
	LEFT JOIN [crm].Company COMP ON C.[CompanyId] = COMP.Id

	--Location
	LEFT JOIN [crm].[Address] CAD ON C.[CompanyAddressId] = CAD.Id
	LEFT JOIN [crm].[Region] RE ON CAD.[RegionId] = RE.Id
	LEFT JOIN [crm].[Country] CO ON RE.CountryId = CO.Id

    WHERE C.IsDeleted = 0 AND C.Id = @CaseId

	SELECT * FROM #CrmCaseOutputEvaluatedModel

	DROP TABLE IF EXISTS #CrmCaseOutputEvaluatedModel

END




