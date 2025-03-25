
CREATE PROCEDURE [crm].[CRMCase_Delete]
	@CaseId UNIQUEIDENTIFIER,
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

    -- Check if the data already exists in the table
    IF NOT EXISTS (SELECT 1 FROM crm.CRMCase WHERE [Id] = @CaseId AND IsDeleted = 0)
    BEGIN
        SET @message = 'Invalid Case Id.';
        SET @data = NULL;
        SET @code = 422;
    END

    ELSE
		BEGIN
            -- Insert the data into the table
            UPDATE crm.CRMCase SET
			[IsDeleted] = 1, 
			[IsActive] = 0,
			[ModifiedBy] = @ActionBy, 
			[Modified] = @ActionDate
			WHERE [Id] = @CaseId

            SET @message = 'Service Case Deleted Successfully.';
            SET @data = null;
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
