
CREATE PROCEDURE [crm].[CRMCaseNote_Add]
	@CaseId UNIQUEIDENTIFIER,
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
			--Check if case to update exists
	IF [crm].[CRMCase_CheckCaseExistsById](@CaseId) = 0
	BEGIN
		SET @message = 'Case with provided Id does not exist';
		SET @code = 422;
	END;

    -- Check if the data already exists in the table
    ELSE IF EXISTS (SELECT 1 FROM crm.CRMCaseNote WHERE [CRMCaseId] = @CaseId AND [Description] = @Note AND IsDeleted = 0)
    BEGIN
        SET @message = 'Duplicate Note for Case.';
        SET @data = NULL;
        SET @code = 409;
    END

    ELSE
		BEGIN
            -- Insert the data into the table
            INSERT crm.CRMCaseNote([CRMCaseId], [Description], [CreatedBy], [Created], [IsActive], [IsDeleted]) 
			VALUES (@CaseId, @Note, @ActionBy, @ActionDate, 1, 0);
            
            SET @message = 'Service Case Note Added Successfully.';
            SET @data = NEWID(); -- Generate a new GUID and assign it to the @data variable
            SET @code = 201;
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
