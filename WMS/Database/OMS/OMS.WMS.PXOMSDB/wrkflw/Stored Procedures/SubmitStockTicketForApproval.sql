

--/*
--	procedure name	:	wrkflw.SubmitStockTicketForApproval
--	created			:	2024-02-23 15:15:00.100
--	author			:	willemm
--	description		:	
--		submit stock-ticket for approval
--	parameters		:	@StockTicketId, stock-ticket being submitted
--						@CurrentUserId, currently logged on user-id
--						@Result(output) 1 - success/-1 - failure indicator
--	sample usage	:	
--		declare @Result int
--		exec @Result=wrkflw.SubmitStockTicketForApproval @StockTicketId, @CurrentUserId, @Result output
--		select @Result [@Result]
--*/
CREATE   procedure [wrkflw].[SubmitStockTicketForApproval](@StockTicketId uniqueidentifier, @CurrentUserId uniqueidentifier, @Result int = -1 output)
as
	begin
		begin try
			set xact_abort on
			
			declare @StockTicketApprovalHeader table(Id uniqueidentifier)
			declare @StockTicketApprovalEvidence table(Id uniqueidentifier, StockTicketApprovalHeaderId uniqueidentifier)
			declare @ApprovalPerson table(WarehouseId uniqueidentifier, PersonId uniqueidentifier, RoleName nvarchar(512));
			
			--	de-activate any existing approvals for this stick-ticket!
			update stah set stah.IsActive=0
			from [wms].[StockTicketApprovalHeader]							stah 
				inner join [wms].[StockTicketApprovalEvidence]				stae 
					on stah.StockTicketApprovalHeaderId=stae.StockTicketApprovalHeaderId
					and stae.IsActive=1
					--	evidence collection has NOT been done yet
					and stae.ApprovalEvidenceStatusId not in (4, 5, 6)
			where stah.IsActive=1
				and stah.StockTicketId=@StockTicketId;

			/*---------------------------------------------------------------------------------------------
				nb!	joins on this cte is ONLY meant for processing a single warehouse!
				> the following are required for an access-approver
					.	oms-person must have corresponding ids user profile: see crm.Person.ids_usr_sub
					.	the ids user profile MUST belong to one of the following roles: admin or wh-manager
					.	the oms person must have access to the warehouse via person-access mapping
			---------------------------------------------------------------------------------------------*/
			with cte_app_persons as (	select pwa.WarehouseId, p.Id PersonId, ids_claim.RoleName
										from wms.StockTicket						stkt
											inner join wms.Warehouse				wh
												on stkt.FromWarehouseId=wh.Id
											inner join wms.PersonWarehouseAccess	pwa
												on wh.Id=pwa.WarehouseId
											inner join crm.Person					p
												on pwa.PersonId=p.Id
											inner join dbo.ids_user_role_claims		ids_claim
												on p.ids_usr_sub=ids_claim.UserId
												and (ids_claim.ClaimType='ith.oms.claims.stktkt.approve'
													and ids_claim.ClaimValue='true')
										where stkt.Id=@StockTicketId)

			--	collect persons to request approval from... NB! only include admin's if no other suitable roles are specified!
			insert @ApprovalPerson(WarehouseId, PersonId, RoleName)
			select d.WarehouseId, d.PersonId, d.RoleName
			from cte_app_persons			d
			where d.RoleName<>'ith.oms.admin'
				or (d.RoleName='ith.oms.admin' and not exists (select d2.RoleName from cte_app_persons d2 where d2.RoleName<>'ith.oms.admin'))

			if not exists (select ap.PersonId from @ApprovalPerson		ap)
				begin
					raiserror ('No Persons available to process this stock-ticket approval submission!', 16, 1)
				end
			else
				begin
					begin transaction

					--	#1	:	create stock-ticket-approval-header
					insert wms.StockTicketApprovalHeader
						(ApprovalId, StockTicketId, IsDeleted, IsActive, Created, CreatedBy)
					output inserted.StockTicketApprovalHeaderId into @StockTicketApprovalHeader(Id)
					select wfa.Id ApprovalId, @StockTicketId StockTicketId
						 , 0 IsDeleted, 1 IsActive, getdate() Created, @CurrentUserId CreatedBy
					from wrkflw.Approval						wfa
						inner join wrkflw.WorkflowType			wft
							on wfa.WorkflowTypeId=wft.Id
							and wft.Code='STK-TKT'
					
					--	#2	:	create approval-evidence against which approval response is being requested
					insert [wms].[StockTicketApprovalEvidence]
						(StockTicketApprovalHeaderId, ActionRequestUrl, PersonId, WarehouseId, Note, ApprovalEvidenceStatusId, IsDeleted, IsActive, Created, CreatedBy)
					output inserted.Id, inserted.StockTicketApprovalHeaderId into @StockTicketApprovalEvidence(Id, StockTicketApprovalHeaderId)
					select distinct stah.Id StockTicketApprovalHeaderId
						, '' ActionRequestUrl
						, ap.PersonId
						, ap.WarehouseId WarehouseId
						, '' Note
						, 2 ApprovalEvidenceStatusId
						, 0 IsDeleted, 1 IsActive, getdate() Created, @CurrentUserId CreatedBy
					from @ApprovalPerson							ap
						cross join @StockTicketApprovalHeader		stah

					--	#3	:	create evidence change trace entries
					insert [wms].[StockTicketApprovalEvidenceChange]
						(StockTicketApprovalEvidenceId, ApprovalEvidenceStatusId, Note, SortId, IsActive, IsDeleted, Created, CreatedBy)
					select stae.Id StockTicketApprovalEvidenceId, stae.ApprovalEvidenceStatusId, stae.Note, 0 SortId, 1 IsActive, 0 IsDeleted, getdate() Created, @CurrentUserId CreatedBy
					from @StockTicketApprovalHeader							_stah
						inner join wms.StockTicketApprovalHeader			stah
							on _stah.Id=stah.StockTicketApprovalHeaderId
						inner join wms.StockTicket							st
							on stah.StockTicketId=st.Id
						inner join wms.StockTicketApprovalEvidence			stae
							on stah.StockTicketApprovalHeaderId=stae.StockTicketApprovalHeaderId

					commit transaction

					set @Result=1
				end
		end try
		begin catch
			throw
		end catch
	end
