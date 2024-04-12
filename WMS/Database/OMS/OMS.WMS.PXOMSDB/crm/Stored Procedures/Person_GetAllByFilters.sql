

CREATE PROC [crm].[Person_GetAllByFilters] --'A917F47E-81B5-4ABF-B5E9-5AF17DDBE691'
@CompanyId UNIQUEIDENTIFIER,
@PageNumber INT = 1,
@PageSize INT = 10,
@Search NVARCHAR(100) = NULL
AS
BEGIN
DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;
			SELECT			
				P.Id PersonId, 
				TitleId, T.[Description] Title, 
				GenderId, G.[Description] Gender,
				DesignationId, D.[Description] Designation,
				P.EmployeeNumber,
				FirstName, Surname, OtherName, 
				DOB, Department,
				IDNumber, 
				PassportNumber 
				FROM crm.Person P
				LEFT JOIN crm.Title T
				ON P.TitleId = T.Id
				LEFT JOIN crm.Gender G
				ON P.GenderId = G.Id
				LEFT JOIN crm.Designation D
				ON P.DesignationId = G.Id
				LEFT JOIN crm.CompanyPerson CP
				ON P.Id = CP.PersonId

    WHERE CP.CompanyId = @CompanyId
        AND (@Search IS NULL OR
            CAST(P.Id AS VARCHAR(36)) = @Search OR
            FirstName LIKE '%' + @Search + '%' OR
            Surname LIKE '%' + @Search + '%' OR
            OtherName LIKE '%' + @Search + '%' OR
            EmployeeNumber LIKE '%' + @Search + '%'
        )
		
    ORDER BY PersonId
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
END
