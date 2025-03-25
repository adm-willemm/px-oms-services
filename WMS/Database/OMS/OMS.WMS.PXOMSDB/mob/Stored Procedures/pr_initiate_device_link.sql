CREATE procedure mob.pr_initiate_device_link
	@PersonId uniqueidentifier
	, @usr_sub uniqueidentifier
	, @DeviceId uniqueidentifier output
as
	declare @OutputTable table(Id uniqueidentifier)
	
	begin try
		begin transaction
			declare @WarehouseId uniqueidentifier

			insert PX_OMS.wms.Warehouse(CompanyId, WarehouseTypeId, Code, [Description], GPSLocation, IsActive, Created, CreatedBy)
			output inserted.Id into @OutputTable
			select p.CompanyId
				, wt.Id WarehouseTypeId
				, p.Id Code
				, 'MOB|'+upper(case when isnull(p.EmployeeNumber, '')<>'' then '('+p.EmployeeNumber+')' else '' end
					+p.Surname+','+p.FirstName) [Description]
					, '' GPSLocation
				, 0 IsActive, getdate() Created, '00000000-0000-0000-0000-000000000000' CreatedBy
			from PX_OMS.crm.Person							p with(nolock, readuncommitted)
				cross join PX_OMS.wms.WarehouseType			wt with(nolock, readuncommitted)
			where p.Id=@PersonId
				and wt.Code='MOB'

			select @WarehouseId=ot.Id
			from @OutputTable				ot
			delete from @OutputTable

			insert PX_OMS.mob.Device(DeviceStatusId, IsActive, Created, CreatedBy)
			output inserted.Id into @OutputTable
			select ds.Id, 0 IsActive, getdate() Created, '00000000-0000-0000-0000-000000000000' CreatedBy
			from PX_OMS.mob.DeviceStatus					ds with(nolock, readuncommitted)
			where ds.Code='REG-LNK'

			select @DeviceId=ot.Id
			from @OutputTable				ot
			delete from @OutputTable

			insert PX_OMS.mob.PersonDevice(PersonId, DeviceId, WarehouseId, ids_usr_sub)
			values(@PersonId, @DeviceId, @WarehouseId, @usr_sub)

			insert PX_IDS.dbo.UserClaims(UserId, ClaimType, ClaimValue)
			values(@usr_sub, 'did', cast(@DeviceId as nvarchar(40)))
			
			--select @DeviceId DeviceId

		commit transaction
	end try
	begin catch
		if @@trancount>0
			rollback transaction

		select error_number() AS ErrorNumber
			, error_severity() AS ErrorSeverity
			, error_state() AS ErrorState
			, error_procedure() AS ErrorProcedure
			, error_line() AS ErrorLine
			, error_message() AS ErrorMessage
	end catch

