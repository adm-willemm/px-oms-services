
CREATE PROCEDURE [crm].[CRMCaseAssignedToUser_Assign]
	@CaseId UNIQUEIDENTIFIER,
	@AssignToTeamId UNIQUEIDENTIFIER,
	@AssignToUserId UNIQUEIDENTIFIER,
    @Comment VARCHAR(500),
	@ActionBy UNIQUEIDENTIFIER,
	@ActionDate DATETIME,
    @message VARCHAR(500) OUTPUT,
    @data VARCHAR(36) OUTPUT,
    @code INT OUTPUT,
	@success BIT OUTPUT
AS
BEGIN  
    SET NOCOUNT ON;
    BEGIN TRY 
        BEGIN TRANSACTION 
		SET @code = 422;
			--Check if case to update exists
	IF [crm].[CRMCase_CheckCaseExistsById](@CaseId) = 0
	BEGIN
		SET @message = 'Invalid Case Id';
	END;

	ELSE IF [crm].[CRMTeam_CheckCRMTeamExistsById](@AssignToTeamId) = 0
	BEGIN
		SET @message = 'Invalid Crm Team Id';
	END;

	ELSE IF [crm].[Person_CheckCRMUserExistsById](@AssignToUserId) = 0
	BEGIN
		SET @message = 'Invalid Crm User Id';
	END;

    ELSE
		BEGIN
            UPDATE crm.CRMCase
			SET CurrentStatusId = 2, CRMCaseStatusId = 2, ModifiedBy = @ActionBy, Modified = @ActionDate
			WHERE Id = @CaseId

			UPDATE CRMCaseAssignedToTeam
			SET CRMTeamId = @AssignToTeamId
			WHERE CRMCaseId = @CaseId

			UPDATE CRMCaseAssignedToUser
			SET PersonId = @AssignToUserId
			WHERE CRMCaseId = @CaseId

			DECLARE @CurrentStatus INT = (SELECT TOP 1 CRMCaseStatusId
										 FROM crm.CRMCaseStatusChange 
										 WHERE CRMCaseId = @CaseId AND IsDeleted = 0
										 ORDER BY SortId DESC);

			DECLARE @CurrentSort INT = (SELECT TOP 1 SortId
											FROM crm.CRMCaseStatusChange 
											WHERE CRMCaseId = @CaseId AND IsDeleted = 0
											ORDER BY SortId DESC);
			IF(@CurrentStatus <> 2)
			BEGIN

				INSERT crm.CRMCaseStatusChange(CRMCaseId, CRMCaseStatusId, AssignedToUserId, 
				SortId, Comment, CreatedBy, Created, IsActive, IsDeleted)
				VALUES(@CaseId, 2, @AssignToUserId, @CurrentSort+1, @Comment, @ActionBy, @ActionDate, 1, 0)
			END

			ELSE
			BEGIN
				UPDATE crm.CRMCaseStatusChange
				SET AssignedToUserId = @AssignToUserId, Comment = @Comment, 
				ModifiedBy = @ActionBy, Modified = @ActionDate
				WHERE CRMCaseId = @CaseId 
				AND IsDeleted = 0
				AND SortId = @CurrentSort
			END	
			
			SET @message = 'Service Case Assigned Successfully.';
			SET @code = 200;
			SET @success = 1
			
        END
        -- Log     
        COMMIT TRANSACTION     
    END TRY     
    BEGIN CATCH  
        SET @message = ERROR_MESSAGE();
        SET @code = 500;
        ROLLBACK TRANSACTION;
        INSERT INTO [dbo].[TbldberrorLog] VALUES (ERROR_NUMBER(), ERROR_MESSAGE(), GETDATE(), ERROR_PROCEDURE())     
    END CATCH   
    SET NOCOUNT OFF;
END;
