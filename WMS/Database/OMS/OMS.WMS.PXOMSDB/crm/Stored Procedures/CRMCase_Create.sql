
CREATE PROCEDURE [crm].[CRMCase_Create]
(
	@CaseTypeId int,
    @CasePriorityId int,
    @CaseAreaId int,
    @CaseSourceId int,
    @CaseProblemTypeId int,
    @CaseProblemTypeOther nvarchar(150),
    @CaseSolutionTypeId int = 0,
    @CaseSolutionTypeOther nvarchar(150) = null,
    @CompanyId uniqueidentifier,
    @CompanyContactPersonId uniqueidentifier,
    @CompanyAddressId uniqueidentifier,
    @CustReferenceNo nvarchar(50) = null,
    @Description nvarchar(550),
    @ProblemDetail nvarchar(150),

	@CRMTeamId UNIQUEIDENTIFIER = NULL,
    @CRMUserId UNIQUEIDENTIFIER = NULL,

	@FileReferenceToken UNIQUEIDENTIFIER,

    @ActionBy UNIQUEIDENTIFIER = NULL,
    @ActionDate DATETIME = NULL,
    @success BIT = 0 OUTPUT,
    @message VARCHAR(500) = '' OUTPUT,
    @data VARCHAR(36) = NULL OUTPUT,
    @code INT = 0 OUTPUT
)
AS
BEGIN  
    SET NOCOUNT ON;
  --  BEGIN TRY 
  --      BEGIN TRANSACTION 

		--DECLARE @tempcase TABLE (Id UNIQUEIDENTIFIER);
		--SET @code = 422;

  --      -- Check if Company, ServiceType, RequestType, CRMTeam, CaseCategory, and Document exist
		--IF [crm].[Company_CheckCompanyExistsById](@CompanyId) = 0
		--BEGIN
		--	SET @message = 'Invalid Company Id';
		--END;

		--ELSE IF [crm].[CRMCaseArea_CheckCaseAreaExistsById](@CaseAreaId) = 0
		--BEGIN
		--	SET @message = 'Invalid Case Area Id';
		--END;
	
		--ELSE IF [crm].[CRMCasePriority_CheckCasePriorityExistsById](@CasePriorityId) = 0
		--BEGIN
		--	SET @message = 'Invalid Case Priority Id';
		--END;

		--ELSE IF [crm].[CRMCaseProblemType_CheckCaseProblemTypeExistsById](@CaseProblemTypeId) = 0
		--BEGIN
		--	SET @message = 'Invalid Problem Type Id';
		--END;

		--ELSE IF [crm].[CRMCaseSolutionType_CheckCaseSolutionTypeExistsById](@CaseSolutionTypeId) = 0
		--BEGIN
		--	SET @message = 'Invalid Solution Type Id';
		--END;

		--ELSE IF [crm].[CRMCaseSource_CheckCaseSourceExistsById](@CaseSourceId) = 0
		--BEGIN
		--	SET @message = 'Invalid Case Source Id';
		--END;

		--ELSE IF [crm].[CRMCaseType_CheckCaseTypeExistsById](@CaseTypeId) = 0
		--BEGIN
		--	SET @message = 'Invalid Case Type Id';
		--END;
	
		--ELSE IF @CRMTeamId IS NOT NULL AND [crm].[CRMTeam_CheckCRMTeamExistsById](@CRMTeamId) = 0
		--BEGIN
		--	SET @message = 'Invalid Crm Team Id';
		--END;
		
		--ELSE IF @CRMUserId IS NOT NULL AND [crm].[Person_CheckCRMUserExistsById](@CRMUserId) = 0
		--BEGIN
		--	SET @message = 'Invalid Crm User Id';
		--END;

		--ELSE IF  [crm].[Company_CheckCompanyContactPersonExists](@CompanyId, @CompanyContactPersonId) = 0
		--BEGIN
		--	SET @message = 'Invalid Company Contact Person';
		--END;

		--ELSE IF  [crm].[Company_CheckCompanyAddressExists](@CompanyId, @CompanyAddressId) = 0
		--BEGIN
		--	SET @message = 'Invalid Company Address';
		--END;
	
		--ELSE IF [doc].[DocumentRMCaseCategory_CheckDocumentExistsByReferenceNo](@FileReferenceToken) = 0
		--BEGIN
		--	SET @message = 'Document with provided Reference Token does not exist';
		--END;

  --      ELSE
  --      BEGIN
  --          DECLARE @newData UNIQUEIDENTIFIER;
        
  --          -- Insert the record
  --          INSERT INTO [crm].[CRMCase] (
		--	[CRMCaseTypeId], 
		--	[CRMCaseStatusId], 
		--	[CRMCasePriorityId],
		--	[CRMCaseAreaId], 
		--	[CRMCaseSourceId], 
		--	[CRMCaseProblemTypeId],
		--	[CRMCaseProblemTypeOther], 
		--	[CRMCaseSolutionTypeId], 
		--	[CRMCaseSolutionTypeOther],
		--	[CRMCaseWorkflowStateId], 
		--	[CompanyId], 
		--	[CompanyContactPersonId], 
		--	[CompanyAddressId],
		--	[ReferenceNo], 
		--	[CustReferenceNo], 
		--	[Description], 
		--	[ProblemDetail],
		--	[CurrentStatusId], 
		--	[MTTRES], 
		--	[MTTRSLV], 
		--	[MTTCLS], 
		--	[MTTVRFY],
		--	[IsDeleted], 
		--	[IsActive], 
		--	[Created], 
		--	[CreatedBy]
  --          )
  --          OUTPUT inserted.Id INTO @tempcase (Id)

		--	VALUES (
		--	@CaseTypeId, 
		--	1, -- 1 for NEW CASE STATUS
		--	@CasePriorityId,
		--	@CaseAreaId, 
		--	@CaseSourceId, 
		--	@CaseProblemTypeId,
		--	@CaseProblemTypeOther, 
		--	@CaseSolutionTypeId, 
		--	@CaseSolutionTypeOther,
		--	2, --For WorkflowStateId ?, 
		--	@CompanyId, 
		--	@CompanyContactPersonId, 
		--	@CompanyAddressId,
		--	[crm].[GetNextReferenceNo](), 
		--	@CustReferenceNo, 
		--	@Description,
		--	@ProblemDetail,
		--	1, -- 1 for NEW CASE STATUS
		--	0.00, 
		--	0.00, 
		--	0.00, 
		--	0.00,
		--	0, 
		--	1, 
		--	@ActionDate,
  --          @ActionBy
  --          );

  --          -- Retrieve the generated CRMCaseId
  --          SELECT @newData = Id FROM @tempcase;

  --          ---- Assigned Case To CRM Team and CRM User
  --          --INSERT [crm].[CRMCaseAssignedToTeam] (CRMCaseId, CRMTeamId)
  --          --VALUES (@newData, @CRMTeamId);

  --          --INSERT [crm].[CRMCaseAssignedToUser] (CRMCaseId, PersonId)
  --          --VALUES (@newData, @CRMUserId);

		--	---------Create Case Status Change as New-------------
		--	INSERT crm.CRMCaseStatusChange
		--	(CRMCaseId, AssignedToUserId, Comment, CRMCaseStatusId, IsDeleted, 
		--	IsActive, SortId, Created, CreatedBy)
		--	VALUES(@newData, @CRMUserId, 'Newly Created Case', 1,
		--	0, 1, 1, @ActionDate, @ActionBy)
		--	-------------------------------------------------------

  --          -- Case Document Upload
  --          INSERT [crm].[CRMCaseDocument] (CRMCaseId, DocumentId, CRMCaseDocumentStatusId, ReferenceNo)
  --          SELECT @newData, Id, 1, @FileReferenceToken FROM [doc].[Document]
		--	WHERE [ReferenceNo] = @FileReferenceToken AND IsDeleted = 0;

  --          SET @data = CONVERT(VARCHAR(36), @newData);
  --          SET @success = 1;
  --          SET @message = 'Case created successfully.';
  --          SET @code = 201;

  --      END
  --      -- Log     
  --      COMMIT TRANSACTION     
  --  END TRY     
  --  BEGIN CATCH  
  --      SET @message = ERROR_MESSAGE();
  --      SET @code = 500;
  --      ROLLBACK TRANSACTION;
  --      INSERT INTO [dbo].[TbldberrorLog] VALUES (ERROR_NUMBER(), ERROR_MESSAGE(), GETDATE(), ERROR_PROCEDURE())     
  --  END CATCH   

    SET NOCOUNT OFF;
END;



--SELECT * FROM [crm].[CompanyAddress]
--SELECT * FROM [crm].[Address]
--SELECT * FROM [crm].[Company]

--SELECT * FROM [crm].[CompanyContactPerson] --Validate
--SELECT * FROM [crm].[CompanyAddress] --Validate
--SELECT * FROM [crm].[CompanyContactPerson] --Validate
--SELECT * FROM [crm].[CRMTeam] --Validate


--SELECT * FROM [crm].[CRMCaseDocument]
