
CREATE FUNCTION [doc].[DocumentRMCaseCategory_CheckDocumentExistsByReferenceNo]
(
    @refNo VARCHAR(36)
)
RETURNS BIT
AS
BEGIN
    DECLARE @Exists BIT

    -- Check if the given Id exists in the table
    IF EXISTS (SELECT 1 FROM doc.Document WHERE ReferenceNo = @refNo AND IsDeleted = 0)
        SET @Exists = 1
    ELSE
        SET @Exists = 0

    RETURN @Exists
END
