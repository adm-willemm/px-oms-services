
CREATE PROCEDURE [crm].[CRMCase_GetByFilters_OLD] 
	@CompanyId VARCHAR(36) = NULL,
    @PageNumber INT = 1,    
    @PageSize INT = 10,    
    @CrmCaseStatusIds NVARCHAR(MAX) = NULL,    
    @CrmCaseCategoryIds NVARCHAR(MAX) = NULL,    
    @CrmRequestTypeIds NVARCHAR(MAX) = NULL,  
    @Search NVARCHAR(50) = NULL  
AS    
BEGIN    
    SET NOCOUNT ON;    
    
    -- Calculate the offset and fetch next rows based on the pagination parameters    
    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;    
    DECLARE @NextRows INT = @PageSize;    
    
    -- Temporary table to store the paginated results    
    CREATE TABLE #TempCrmCaseData (    
        Id UNIQUEIDENTIFIER,    
        ServiceTypeId INT,  
		ServiceType VARCHAR(100),
        RequestTypeId INT,    
		RequestType VARCHAR(100),
        CaseCategoryId INT,   
		CaseCategory VARCHAR(100),
        ServiceCaseItemId INT,  
		ServiceCaseItem VARCHAR(100),
        CaseCurrentStatusId INT,    
		CaseStatus VARCHAR(100),
        CompanyId UNIQUEIDENTIFIER,  
		CompanyName VARCHAR(100),
		[Location] VARCHAR(200),
        ReferenceNo NVARCHAR(50),    
        [Description] NVARCHAR(MAX),    
        ReferenceCRMCaseId UNIQUEIDENTIFIER,    
        CurrentStatusId INT,    
        MTTRES FLOAT,    
        MTTRSLV FLOAT,    
        MTTCLS FLOAT,    
        MTTVRFY FLOAT,    
        Created DATETIMEOFFSET,    
        CreatedBy UNIQUEIDENTIFIER,    
        TeamId UNIQUEIDENTIFIER,  
		TeamName VARCHAR(100),   
        PersonId UNIQUEIDENTIFIER,    
        TitleId INT,    
        GenderId INT,    
        DesignationId INT,  
		Designation NVARCHAR(100),
        FirstName NVARCHAR(50),    
        Surname NVARCHAR(50),    
        OtherName NVARCHAR(50),    
        DOB DATE,    
        IDNumber NVARCHAR(50),    
        PassportNumber NVARCHAR(50),    
        EmployeeNumber NVARCHAR(50),    
        Department NVARCHAR(50),   
		
        CaseStatusCode NVARCHAR(50),  
        CaseStatusDescription NVARCHAR(MAX),    
    );    
    
    -- Dynamic SQL query to handle multiple filter values    
    DECLARE @SQLQuery NVARCHAR(MAX) = '    
    INSERT INTO #TempCrmCaseData    
    SELECT DISTINCT    
        C.Id,    
        C.CRMServiceTypeId,
		CST.[Description] CRMServiceType,
        C.CRMRequestTypeId,    
		CRT.[Description] CRMRequestType,
        C.CRMCaseCategoryId,    
		CCC.[Description] CRMCaseCategory,
        C.CRMServiceCaseItemId,    
		CCI.[Description] CRMServiceCaseItem,
        C.CRMCaseStatusId,    
		CS.[Description] CRMCaseStatus,
        C.CompanyId,   
		CP.[RetailerName] CompanyName,
		A.Line1,
        C.ReferenceNo,    
        C.[Description],    
        C.ReferenceCRMCaseId,    
        C.CurrentStatusId,    
        C.MTTRES,    
        C.MTTRSLV,    
        C.MTTCLS,    
        C.MTTVRFY,    
        C.Created,    
        C.CreatedBy,    
        CAT.CRMTeamId TeamId, 
		T.[Description] TeamName, 
        ATU.PersonId [AssignedUserId],    
        P.[TitleId],    
        P.GenderId,    
        P.DesignationId,    
		D.[Description],
        P.FirstName,    
        P.Surname,    
        P.OtherName,    
        P.DOB,    
        P.IDNumber,    
        P.PassportNumber,    
        P.EmployeeNumber,    
        P.Department,    

        CS.Code,  
        CS.[Description]  
		
    FROM crm.CRMCase C    

	LEFT JOIN crm.CRMServiceType CST ON C.CRMServiceTypeId = CST.Id
	LEFT JOIN crm.CRMRequestType CRT ON C.CRMRequestTypeId = CRT.Id
	LEFT JOIN crm.CRMServiceCaseItem CCI ON C.CRMServiceCaseItemId = CCI.Id
	LEFT JOIN crm.CRMCaseCategory CCC ON C.CRMCaseCategoryId = CCC.Id

    LEFT JOIN crm.CRMCaseAssignedToTeam CAT ON C.Id = CAT.CRMCaseId    
    LEFT JOIN crm.CRMTeam T ON CAT.CRMTeamId = T.Id    
    LEFT JOIN crm.CRMCaseAssignedToUser ATU ON C.Id = ATU.CRMCaseId    
    LEFT JOIN crm.Person P ON ATU.PersonId = P.Id    

    LEFT JOIN crm.CRMCaseStatus CS ON C.CRMCaseStatusId = CS.Id    
	LEFT JOIN crm.Company CP ON C.CompanyId = CP.Id  
	LEFT JOIN crm.CompanyAddress CA ON C.CompanyId = CA.CompanyId  
	LEFT JOIN crm.[Address] A ON CA.AddressId = A.Id

	LEFT JOIN crm.Designation D ON P.DesignationId = D.Id
	
    WHERE C.IsDeleted = 0 ';    

    
    -- Append filter conditions based on provided parameter values    
    IF @CRMCaseStatusIds IS NOT NULL    
        SET @SQLQuery += ' AND C.CRMCaseStatusId IN (' + @CRMCaseStatusIds + ')';    
    
    IF @CRMCaseCategoryIds IS NOT NULL    
        SET @SQLQuery += ' AND C.CRMCaseCategoryId IN (' + @CRMCaseCategoryIds + ')';    
    
    IF @CRMRequestTypeIds IS NOT NULL    
        SET @SQLQuery += ' AND C.CRMRequestTypeId IN (' + @CRMRequestTypeIds + ')';    
  
    IF @Search IS NOT NULL  
 BEGIN  
  SET @SQLQuery += ' AND C.CompanyId LIKE ''%'' + @Search + ''%''   
       OR ATU.PersonId LIKE ''%'' + @Search + ''%''   
       OR C.Id LIKE ''%'' + @Search + ''%''';  
 END  
  
    SET @SQLQuery += '     
    GROUP BY C.Id,    
        C.CRMServiceTypeId,
		CST.[Description],
        C.CRMRequestTypeId,    
		CRT.[Description],
        C.CRMCaseCategoryId,    
		CCC.[Description],
        C.CRMServiceCaseItemId,    
		CCI.[Description],
        C.CRMCaseStatusId,    
		CS.[Description],
        C.CompanyId,   
		CP.[RetailerName],
		A.Line1,
        C.ReferenceNo,    
        C.[Description],    
        C.ReferenceCRMCaseId,    
        C.CurrentStatusId,    
        C.MTTRES,    
        C.MTTRSLV,    
        C.MTTCLS,    
        C.MTTVRFY,    
        C.Created,    
        C.CreatedBy,    
        CAT.CRMTeamId, 
		T.[Description], 
        ATU.PersonId,    
        P.[TitleId],    
        P.GenderId,    
        P.DesignationId,    
		D.[Description],
        P.FirstName,    
        P.Surname,    
        P.OtherName,    
        P.DOB,    
        P.IDNumber,    
        P.PassportNumber,    
        P.EmployeeNumber,    
        P.Department,    

        CS.Code,  
        CS.[Description]
		';  
  
-- Insert paginated results into the temporary table    
EXECUTE sp_executesql    
    @SQLQuery,  
    N'@Search NVARCHAR(50)',  
    @Search = @Search;   
  
-- Retrieve the paginated results    
SELECT DISTINCT *  INTO #NewTempCaseData    
FROM #TempCrmCaseData       
    
SELECT DISTINCT Id, [CompanyId], [CompanyName], 
				ServiceTypeId, ServiceType, 
				RequestTypeId, RequestType,
				CaseCategoryId, CaseCategory,
				ServiceCaseItemId,  ServiceCaseItem,
				CurrentStatusId, CaseStatus,
				CaseStatusCode, CaseStatusDescription,
				TeamId, TeamName,
				[Description], [Location], 
				MTTRES, MTTRSLV, 
				MTTCLS, MTTVRFY, 
				ReferenceCRMCaseId, ReferenceNo, 
				Created, CreatedBy, 
				PersonId 
				
				INTO #CrmCaseOutputModel FROM #NewTempCaseData     
				ORDER BY Created OFFSET @Offset ROWS FETCH NEXT @NextRows ROWS ONLY; 

SELECT DISTINCT NEWID() RegionId, 'Test Name' CompanyName, 
				'Test Type' CompanyType, 'Test Location' CompanyAddress
				INTO #CompanyDetailsModel 
				FROM #NewTempCaseData  

SELECT DISTINCT Id AS CaseId, TeamId, TeamName 
				INTO #CRMCaseAssignedToTeamModel 
				FROM #NewTempCaseData 
				WHERE TeamId IS NOT NULL   
  
SELECT NT.Id CaseId, PersonId, 
				TitleId, T.[Description] Title, 
				GenderId, G.[Description] Gender,
				DesignationId, Designation,
				EmployeeNumber
				FirstName, Surname, OtherName, 
				DOB, Department,
				IDNumber, 
				PassportNumber 
				INTO #CRMCaseAssignedToUserModel 
				FROM #NewTempCaseData NT
				LEFT JOIN crm.Title T
				ON NT.TitleId = T.Id
				LEFT JOIN crm.Gender G
				ON NT.GenderId = G.Id
				WHERE NT.PersonId IS NOT NULL

  
SELECT  NT.[Id] CaseId, CD.DocumentId,
				CD.CRMCaseDocumentStatusId CaseDocumentStatusId, 
				CDS.[Description] CaseDocumentStatus,
				CD.ReferenceNo DocumentReferenceNo    
				INTO #CRMCaseDocumentModel 
				FROM crm.CRMCaseDocument CD
				INNER JOIN #NewTempCaseData NT  
				ON NT.Id = CD.CRMCaseId
				INNER JOIN crm.CRMCaseDocumentStatus CDS
				ON CD.CRMCaseDocumentStatusId = CDS.Id
  
  
SELECT  DISTINCT NT.Id CaseId, CN.Id CaseNoteId, CN.[Description] CaseNote
				INTO #CRMCaseNoteModel    
				FROM crm.CRMCaseNote CN
				INNER JOIN 
				#NewTempCaseData NT
				ON CN.CRMCaseId = NT.Id

  
SELECT  DISTINCT NT.Id CaseId, CSC.Id CaseStatusChangeId,
				CS.[Description] CaseStatus,
				CSC.AssignedToUserId,
				CSC.Comment,
				CSC.SortId
				INTO #CRMCaseStatusChangeModel 
				FROM crm.CRMCaseStatusChange CSC
				INNER JOIN #NewTempCaseData NT
				ON NT.Id = CSC.CRMCaseId
				INNER JOIN crm.CRMCaseStatus CS
				ON CSC.CRMCaseStatusId = CS.Id

  
SELECT COUNT(Id) AS TotalCases FROM [crm].[CRMCase] totalCases
SELECT * FROM #CrmCaseOutputModel   
SELECT * FROM #CompanyDetailsModel
SELECT * FROM #CRMCaseAssignedToTeamModel    
SELECT * FROM #CRMCaseAssignedToUserModel    
SELECT * FROM #CRMCaseDocumentModel    
SELECT * FROM #CRMCaseNoteModel    
SELECT * FROM #CRMCaseStatusChangeModel  
  
-- Clean up temporary table    
DROP TABLE IF EXISTS #TempCrmCaseData;    
DROP TABLE IF EXISTS #NewTempCaseData;    
DROP TABLE IF EXISTS #CrmCaseOutputModel; 
DROP TABLE IF EXISTS #CompanyDetailsModel
DROP TABLE IF EXISTS #CRMCaseAssignedToTeamModel;    
DROP TABLE IF EXISTS #CRMCaseAssignedToUserModel;    
DROP TABLE IF EXISTS #CRMCaseDocumentModel;    
DROP TABLE IF EXISTS #CRMCaseDocumentStatusModel;    
DROP TABLE IF EXISTS #CRMCaseNoteModel;    
DROP TABLE IF EXISTS #CRMCaseStatusChangeModel;    
  
END
