
/*
	procedure name	:	dbo.PersonAccess_Modify
	created			:	2024-02-09
	author			:	willemm
	description		:	
		support for person access modification against company or warehouse
	parameters		:	@AccessList with following attributes:
							> type	:	company/warehouse
							> actid	:	action-id of 1 - add access/-1 - remove access
							> pid	:	person for whom access is being modified
										(nb! can only be one of the ithuba/zamani/paytronix companies)
						@Result(output) 1 - success/-1 - failure indicator
	sample usage	:
	
		declare @Result int
		exec [dbo].[PersonAccess_Modify]
			@AccessList = N'{
			  "type": "company/warehouse",
			  "actid": "-1/1",
			  "pid": "valid-person-id-here",
			  "Id": [
				"company-id",
				...
				"company-id"
			  ]
			}',
			@Result = @Result output;
	
		select @Result [@Result]
*/
CREATE procedure [dbo].[PersonAccess_Modify](@AccessList nvarchar(max), @Result int= 0 output) as
begin
	declare 
		@err_message nvarchar(50)
		, @Type varchar(50)
		, @ActionId int
		, @PersonId uniqueidentifier
	declare @IdList table (Id uniqueidentifier)

    begin try
        set @Result = 0;
        
        -- Extracting @Type, @ActionId, and @PersonId from JSON
        select 
            @Type = json_value(@AccessList, '$.type'),
            @ActionId = json_value(@AccessList, '$.actid'),
            @PersonId = json_value(@AccessList, '$.pid');

        -- Inserting IDs into @IdList from JSON array
        insert into @IdList(Id)
        select value
        from openjson(@AccessList, '$.id')
        with (value uniqueidentifier '$');
		
		----	NB!	uncomment for debugging!
		--select @Type [@Type], @ActionId [@ActionId], @PersonId [@PersonId]
		--select d.*
		--from @IdList		d
		
		--	we want to insert/delete person-access for either company/warehouse!
		if (@Type = 'company')
			begin
				--	insert company access for specified person
				if (@ActionId=1)
					begin
						--select @Type [@Type], @ActionId [@ActionId]

						--	insert unique access to companies
						insert crm.PersonCompanyAccess(PersonId, CompanyId)
						select @PersonId, d.Id CompanyId
						from (	select _list.Id, _existing.*
								from @IdList										_list
									left outer join crm.PersonCompanyAccess			_existing
										on _list.Id=_existing.CompanyId
										and _existing.PersonId=@PersonId
								where _existing.CompanyId is null
									)	d
							inner join crm.Company						c
								on d.Id=c.Id

						set @Result=1
					end
				else if (@ActionId = -1) -- Delete
					begin
						--select @Type [@Type], @ActionId [@ActionId]
					
						--	drop existing access to companies
						delete _existing
						from @IdList										_list
							inner join crm.PersonCompanyAccess			_existing
								on _list.Id=_existing.CompanyId
								and _existing.PersonId=@PersonId

						set @Result=1
					end
				else
					begin
						set @Result=-1
						set @err_message='Unsupported action-id('+cast(@ActionId as nvarchar(10))+') specified for "company!"'
						raiserror (@err_message, 16, 1)
					end
			end
		else if (@Type = 'warehouse')
			begin
				if (@ActionId = 1)
					begin
						--select @Type [@Type], @ActionId [@ActionId]
					
						--	insert unique access to warehouses
						insert wms.PersonWarehouseAccess(PersonId, WarehouseId)
						select @PersonId, d.Id WarehouseId
						from (	select _list.Id, _existing.*
								from @IdList										_list
									left outer join wms.PersonWarehouseAccess		_existing
										on _list.Id=_existing.WarehouseId
										and _existing.PersonId=@PersonId
								where _existing.WarehouseId is null
									)	d
							inner join wms.Warehouse						w
								on d.Id=w.Id

						set @Result=1
					end
				else if (@ActionId = -1)
					begin
						select @Type [@Type], @ActionId [@ActionId]
					
						--	drop existing access to warehouses
						delete _existing
						from @IdList										_list
							inner join wms.PersonWarehouseAccess			_existing
								on _list.Id=_existing.WarehouseId
								and _existing.PersonId=@PersonId

						set @Result=1
					end
				else
					begin
						set @Result=-1
						set @err_message='Unsupported action-id('+cast(@ActionId as nvarchar(10))+') specified for "warehouse!"'
						raiserror (@err_message, 16, 1)
					end
			end
		else
			begin
				set @Result=-1
				set @err_message='Unsupported access-type('+cast(@ActionId as nvarchar(10))+')!"'
				raiserror (@err_message, 16, 1)
			end
	end try
    begin catch
		set @Result=-1
		declare 
			@ErrorMessage nvarchar(4000)
			, @ErrorSeverity int
			, @ErrorState int

        select
            @ErrorMessage = error_message(),
            @ErrorSeverity = error_severity(),
            @ErrorState = error_severity();

        raiserror(@ErrorMessage, @ErrorSeverity, @ErrorState);
    end catch
end

