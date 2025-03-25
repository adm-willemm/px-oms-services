
CREATE PROCEDURE [crm].[CRMCaseNote_Delete]
	@NoteId UNIQUEIDENTIFIER,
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
    IF NOT EXISTS (SELECT 1 FROM crm.CRMCaseNote WHERE [Id] = @NoteId AND IsDeleted = 0)
    BEGIN
        SET @message = 'Invalid Case Note Id.';
        SET @data = NULL;
        SET @code = 409;
    END

    ELSE
		BEGIN
            -- Insert the data into the table
            UPDATE crm.CRMCaseNote SET
			[IsDeleted] = 1, 
			[IsActive] = 0,
			[ModifiedBy] = @ActionBy, 
			[Modified] = @ActionDate
			WHERE [Id] = @NoteId

            SET @message = 'Service Case Note Deleted Successfully.';
            SET @data = NULL; -- Generate a new GUID and assign it to the @data variable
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





