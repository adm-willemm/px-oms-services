
CREATE FUNCTION [crm].[GetNextReferenceNo]()
RETURNS NVARCHAR(10)
AS
BEGIN
    DECLARE @LastReferenceNo NVARCHAR(10);
    DECLARE @NextReferenceNo NVARCHAR(10);

    -- Get the last reference number from the table
    SELECT TOP 1 @LastReferenceNo = [ReferenceNo]
    FROM [crm].[CRMCase]
    ORDER BY [ReferenceNo] DESC;

    -- If no reference number is found, start with REF-000
    IF ISNULL(@LastReferenceNo,'') = ''
    BEGIN
        SET @NextReferenceNo = 'REF-000';
    END
    ELSE
    BEGIN
        -- Extract the numeric portion of the last reference number
        DECLARE @LastReferenceNoNumber INT;
        SET @LastReferenceNoNumber = CONVERT(INT, SUBSTRING(@LastReferenceNo, 5, LEN(@LastReferenceNo) - 4));

        -- Increment the numeric portion and format it with leading zeros
        DECLARE @NextReferenceNoNumber INT;
        SET @NextReferenceNoNumber = @LastReferenceNoNumber + 1;
        SET @NextReferenceNo = 'REF-' + RIGHT('000' + CONVERT(NVARCHAR(3), @NextReferenceNoNumber), 3);
    END;

    RETURN @NextReferenceNo;
END;
