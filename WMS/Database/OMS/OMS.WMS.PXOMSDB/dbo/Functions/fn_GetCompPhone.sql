
CREATE FUNCTION [dbo].[fn_GetCompPhone] 
(	
	-- Add the parameters for the function here
	@CompanyID uniqueidentifier, 
	@Type varchar(100)
)
RETURNS 
@Phone TABLE 
(
	-- Add the column definitions for the TABLE variable here
	phon_type varchar(100),
	Phon_Number varchar(100),
	Phon_UpdatedDate DateTime
)
AS
BEGIN
	INSERT INTO @Phone
	SELECT TOP 1 case when @Type = 'Telephone' then 'Primary Phone'
					  when @Type = 'Fax' then 'Fax' 
					  when @Type = 'Mobile' then 'Remote Phone'
				 end as 'Heading',
				 REPLACE(REPLACE(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(CD.ContactValue, CHAR(9), ''), CHAR(10), ''), CHAR(13), ''))), '+', ''), '-', '') ContactValue, CD.Modified
					  --REPLACE(trim(CD.ContactValue), '+27', '0') ContactValue, CD.Modified
	FROM crm.ContactDetail CD 
	WHERE CD.CompanyId = @CompanyID AND CD.IsActive = 1 and CD.IsDeleted = 0 AND (case when @Type = 'Telephone' then 1
																					   when @Type = 'Toll Free' then 2
																					   when @Type = 'Fax' then 3 
																					   when @Type = 'EMail' then 4
																					   when @Type = 'Mobile' then 5
																					   when @Type = 'Website' then 6
																				  end ) = cd.ContactDetailTypeId
	ORDER BY Modified DESC

	IF(NOT EXISTS(SELECT * FROM @Phone))
	BEGIN
		INSERT INTO @Phone
		VALUES (null,null, null)
	END
	
	RETURN 
END

