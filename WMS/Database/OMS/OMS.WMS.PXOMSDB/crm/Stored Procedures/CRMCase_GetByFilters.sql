
CREATE PROCEDURE [crm].[CRMCase_GetByFilters] 
(
    @PageNumber INT = 1,    
    @PageSize INT = 10,    
    @CaseStatusIds NVARCHAR(MAX) = NULL,
    @CaseTypeIds NVARCHAR(MAX) = NULL,
    @Search NVARCHAR(50) = NULL  
)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Calculate the offset and fetch next rows based on the pagination parameters    
    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;    
    DECLARE @NextRows INT = @PageSize;    

	CREATE TABLE #CrmCaseOutputEvaluatedModel
	(
    Id UNIQUEIDENTIFIER,
    CaseTypeId INT,
    CaseType NVARCHAR(255),
    CaseStatusId INT,
    CaseStatus NVARCHAR(255),
    CasePriorityId INT,
    CasePriority NVARCHAR(255),
    CaseAreaId INT,
    CaseArea NVARCHAR(255),
    CaseSourceId INT,
    CaseSource NVARCHAR(255),
    CaseProblemTypeId INT,
    CaseProblemType NVARCHAR(255),
    CaseSolutionTypeId INT,
    CaseSolutionType NVARCHAR(255),
    CaseWorkflowStateId INT,
    CaseProblemTypeOther NVARCHAR(255),
    CaseSolutionTypeOther NVARCHAR(255),
    CompanyContactPersonId UNIQUEIDENTIFIER,
    ContactGender NVARCHAR(50),
    ContactTitle NVARCHAR(50),
    ContactFirstName NVARCHAR(255),
    ContactOtherName NVARCHAR(255),
    ContactSurname NVARCHAR(255),
    ContactDesignation NVARCHAR(255),
    CompanyId UNIQUEIDENTIFIER,
    CompanyName NVARCHAR(255),
    TradingAs NVARCHAR(255),
    CompanyAddressId UNIQUEIDENTIFIER,
    Line1 NVARCHAR(255),
    Line2 NVARCHAR(255),
    Line3 NVARCHAR(255),
    Line4 NVARCHAR(255),
    City NVARCHAR(255),
    PostalCode NVARCHAR(50),
    RegionId UNIQUEIDENTIFIER,
    Region NVARCHAR(255),
    Country NVARCHAR(255),
    AssignedTeam NVARCHAR(255),
    AssignedPerson NVARCHAR(255),
    ReferenceNo NVARCHAR(50),
    CustReferenceNo NVARCHAR(50),
    [Description] NVARCHAR(MAX),
    ProblemDetail NVARCHAR(MAX),
    ReferenceCRMCaseId UNIQUEIDENTIFIER,
    CurrentStatusId INT,
    Created DATETIME,
    CreatedBy NVARCHAR(255)
	);


    -- Construct and execute the query
    DECLARE @SqlQuery NVARCHAR(MAX);

    SET @SqlQuery = 
        N'
		INSERT INTO #CrmCaseOutputEvaluatedModel

		SELECT
		C.[Id],
		[CRMCaseTypeId], 
		CT.[Description] CaseType,

		[CRMCaseStatusId], 
		CS.[Description] CaseStatus,

		[CRMCasePriorityId], 
		CP.[Description] CasePriority,

		[CRMCaseAreaId], 
		CA.[Description] CaseArea,

		[CRMCaseSourceId],
		CSO.[Description] CaseSource,

		[CRMCaseProblemTypeId], 
		CP.[Description] CaseProblemType,

		[CRMCaseSolutionTypeId], 
		CST.[Description] CaseSolutionType,

		[CRMCaseWorkflowStateId], 
		[CRMCaseProblemTypeOther] CaseProblemTypeOther,
		[CRMCaseSolutionTypeOther] CaseSolutionTypeOther,

		--Contact Person Details
		[CompanyContactPersonId], 
		G.[Description] ContactGender,
		T.[Description] ContactTitle,
		P.[FirstName] ContactFirstName,
		P.[OtherName],
		P.[Surname],
		D.[Description] Designation,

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
		C.[Created], 
		C.[CreatedBy]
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

       WHERE C.IsDeleted = 0 ';

	   -- Create a dynamic SQL query to handle the filters and search
		IF @CaseStatusIds IS NOT NULL
		BEGIN
			SET @SQLQuery += ' AND C.CRMCaseStatusId IN (' + @CaseStatusIds + ')';
		END;

		IF @CaseTypeIds IS NOT NULL
		BEGIN
			SET @SQLQuery +=  ' AND C.CRMCaseTypeId IN (' + @CaseTypeIds + ')';
		END;

		IF @Search IS NOT NULL
		BEGIN
			SET @SQLQuery += ' AND C.CompanyId LIKE ''%'' + @Search + ''%''   
		   OR C.Id LIKE ''%'' + @Search + ''%''';  
		END;

-- Insert paginated results into the temporary table    
EXECUTE sp_executesql    
    @SQLQuery,  
    N'@Search NVARCHAR(50)',  
    @Search = @Search;   

	SELECT COUNT(Id) FROM crm.CRMCase
	SELECT * FROM #CrmCaseOutputEvaluatedModel     
	ORDER BY Created OFFSET @Offset ROWS FETCH NEXT @NextRows ROWS ONLY; 
    
	DROP TABLE IF EXISTS #CrmCaseOutputEvaluatedModel
    SET NOCOUNT OFF;
END;


