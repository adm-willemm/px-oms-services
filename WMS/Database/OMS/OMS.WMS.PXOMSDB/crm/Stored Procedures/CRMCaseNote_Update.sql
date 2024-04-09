
CREATE PROCEDURE [crm].[CRMCaseNote_Update]
	@NoteId UNIQUEIDENTIFIER,
    @Note VARCHAR(500),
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

		IF NOT EXISTS(SELECT 1 FROM crm.CRMCaseNote WHERE Id = @NoteId)
		BEGIN
			SET @message = 'Ìnvalid Case Note Id.';
			SET @code = 409
		END

		ELSE
		BEGIN
			-- Insert the data into the table
			UPDATE crm.CRMCaseNote SET
			[Description] = @Note, 
			[ModifiedBy] = @ActionBy, 
			[Modified] = @ActionDate
			WHERE [Id] = @NoteId

			SET @message = 'Service Case Note Updated Successfully.';
			SET @data = NEWID(); -- Generate a new GUID and assign it to the @data variable
			SET @code = 200;
			SET @success = 1
			-- Log     
		END
        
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
