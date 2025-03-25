
CREATE PROCEDURE [doc].[Document_CreateDocument]
    @DocumentCategoryId int,
    @DocumentTypeId int,
    @Description nvarchar(100),
    @Comment nvarchar(250),
    @FileName nvarchar(100),
    @MimeType nvarchar(50),
    @HashSignature nvarchar(150),
    @ReferenceNo uniqueidentifier,
    @EncryptionSalt uniqueidentifier,
    @StorageDirectory nvarchar(150),
    @SourcedFrom nvarchar(150),
    @ActionDate datetimeoffset(7),
    @ActionBy uniqueidentifier,

    @message VARCHAR(500) = '' OUTPUT,
    @data VARCHAR(36) = NULL OUTPUT,
    @code INT = 0 OUTPUT,
	@success BIT = 0 OUTPUT

AS
BEGIN
    SET NOCOUNT ON;

    -- Check for duplicates
    IF EXISTS (SELECT 1 FROM [doc].[Document] WHERE [ReferenceNo] = @ReferenceNo)
    BEGIN
        SET @message = 'Duplicate record found';
        SET @code = 1;
        RETURN;
    END

    BEGIN TRY
        -- Insert the new record
        INSERT INTO [doc].[Document] (
            [DocumentCategoryId], [DocumentTypeId], [Description], [Comment], [FileName],
            [MimeType], [HashSignature], [ReferenceNo], [EncryptionSalt], [StorageDate],
            [StorageDirectory], [SourcedFrom], [UploadedBy], [IsDeleted], [IsActive],
            [Created], [CreatedBy]
        )
        VALUES (
            @DocumentCategoryId, @DocumentTypeId, @Description, @Comment, @FileName,
            @MimeType, @HashSignature, @ReferenceNo, @EncryptionSalt, @ActionDate,
            @StorageDirectory, @SourcedFrom, @ActionBy, 0, 1,
            @ActionDate, @ActionBy
        );

        SET @message = 'Document created successfully';
        SET @code = 0;
		SET @success = 1
    END TRY
    BEGIN CATCH
        SET @message = ERROR_MESSAGE();
        SET @code = 2;
    END CATCH;
END

