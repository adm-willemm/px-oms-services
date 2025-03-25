
CREATE PROCEDURE [crm].[CRMCase_Update]
(
    @CaseId UNIQUEIDENTIFIER,
    @CaseTypeId INT,
    @CasePriorityId INT,
    @CaseAreaId INT,
    @CaseSourceId INT,
    @CaseProblemTypeId INT,
    @CaseProblemTypeOther NVARCHAR(150),
    @CaseSolutionTypeId INT,
    @CaseSolutionTypeOther NVARCHAR(150),
    @CompanyId UNIQUEIDENTIFIER,
    @CompanyContactPersonId UNIQUEIDENTIFIER,
    @CompanyAddressId UNIQUEIDENTIFIER,
    @CustReferenceNo NVARCHAR(50),
    @Description NVARCHAR(550),
    @ProblemDetail NVARCHAR(150),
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

   -- BEGIN TRY 
   --     BEGIN TRANSACTION 

   --     DECLARE @tempcase TABLE (Id UNIQUEIDENTIFIER);
   --     SET @code = 422;

   --     -- Check if Case exists
   --     IF NOT EXISTS (SELECT 1 FROM [crm].[CRMCase] WHERE [Id] = @CaseId)
   --     BEGIN
   --         SET @message = 'Invalid Case Id';
   --     END;
   --     ELSE
   --     BEGIN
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

   --         ELSE
   --         BEGIN
   --             -- Update the record
   --             UPDATE [crm].[CRMCase]
   --             SET
   --                 [CRMCaseTypeId] = @CaseTypeId,
   --                 [CRMCasePriorityId] = @CasePriorityId,
   --                 [CRMCaseAreaId] = @CaseAreaId,
   --                 [CRMCaseSourceId] = @CaseSourceId,
   --                 [CRMCaseProblemTypeId] = @CaseProblemTypeId,
   --                 [CRMCaseProblemTypeOther] = @CaseProblemTypeOther,
   --                 [CRMCaseSolutionTypeId] = @CaseSolutionTypeId,
   --                 [CRMCaseSolutionTypeOther] = @CaseSolutionTypeOther,
   --                 [CompanyId] = @CompanyId,
   --                 [CompanyContactPersonId] = @CompanyContactPersonId,
   --                 [CompanyAddressId] = @CompanyAddressId,
   --                 [CustReferenceNo] = @CustReferenceNo,
   --                 [Description] = @Description,
   --                 [ProblemDetail] = @ProblemDetail,
   --                 -- To Update other fields as needed
   --                 [Modified] = @ActionDate,
   --                 [ModifiedBy] = @ActionBy
   --             WHERE [Id] = @CaseId;

   --             -- Update or insert other related tables

   --             SET @data = NULL;
   --             SET @success = 1;
   --             SET @message = 'Case updated successfully.';
   --             SET @code = 200;
   --         END
   --     END

   --     -- Log     
   --     COMMIT TRANSACTION     
   -- END TRY     
   -- BEGIN CATCH  
   --     SET @message = ERROR_MESSAGE();
   --     SET @code = 500;
   --     ROLLBACK TRANSACTION;
   --     INSERT INTO [dbo].[TbldberrorLog] VALUES (ERROR_NUMBER(), ERROR_MESSAGE(), GETDATE(), ERROR_PROCEDURE())     
   -- END CATCH   

    SET NOCOUNT OFF;
END;
