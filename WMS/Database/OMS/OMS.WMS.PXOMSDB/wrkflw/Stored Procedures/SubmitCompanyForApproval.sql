
/*
	procedure name	:	wrkflw.SubmitCompanyForApproval
	created			:	2024-02-23 15:15:00.100
	author			:	willemm
	description		:	
		submit company for approval
	parameters		:	@CompanyId, stock-ticket being submitted
						@CurrentUserId, currently logged on user-id
						@Result(output) 1 - success/-1 - failure indicator
	sample usage	:	
		declare @Result int
		exec @Result=wrkflw.SubmitCompanyForApproval @CompanyId, @CurrentUserId, @Result output
		select @Result [@Result]
*/
CREATE   procedure [wrkflw].[SubmitCompanyForApproval](@CompanyId uniqueidentifier, @CurrentUserId uniqueidentifier, @Result int = -1 output)
as

	begin
		begin try
			set xact_abort on
			
			declare @CompanyApprovalHeader table(Id uniqueidentifier)
			declare @CompanyApprovalEvidence table(Id uniqueidentifier, CompanyApprovalHeaderId uniqueidentifier)
			declare @ApprovalPerson table(CompanyId uniqueidentifier, PersonId uniqueidentifier, RoleName nvarchar(512));
			
			---------------------------------------------------------------------------------------------
			--	nb!	joins on this cte is ONLY meant for processing a single warehouse!
			---------------------------------------------------------------------------------------------
			with cte_app_persons as (	select pca.CompanyId, p.Id PersonId, p.DesignationId, ids_claim.RoleName
										from crm.Company							c
											inner join crm.PersonCompanyAccess		pca
												on c.Id=pca.CompanyId
											inner join crm.Person					p
												on pca.PersonId=p.Id
											inner join dbo.ids_user_role_claims		ids_claim
												on p.ids_usr_sub=ids_claim.UserId
												and (ids_claim.ClaimType='ith.oms.claims.crm.comp.approve'
													and ids_claim.ClaimValue='true')
										where c.Id=@CompanyId)

			--	collect persons to request approval from... NB! only include admin's if no other suitable roles are specified!
			insert @ApprovalPerson(CompanyId, PersonId, RoleName)
			select d.CompanyId, d.PersonId, d.RoleName
			from cte_app_persons			d
			where d.RoleName<>'ith.oms.admin'
				or (d.RoleName='ith.oms.admin' and not exists (select d2.RoleName from cte_app_persons d2 where d2.RoleName<>'ith.oms.admin'))

			if not exists (select ap.PersonId from @ApprovalPerson		ap)
				begin
					raiserror ('No Persons available to process this company approval submission!', 16, 1)
				end
			else
				begin
					begin transaction
					
					--	#1	:	create stock-ticket-approval-header
					insert crm.CompanyApprovalHeader
					(ApprovalId, CompanyId, IsDeleted, IsActive, Created, CreatedBy)
					output inserted.CompanyApprovalHeaderId into @CompanyApprovalHeader(Id)
					select wfa.Id ApprovalId, @CompanyId StockTicketId
						 , 0 IsDeleted, 1 IsActive, getdate() Created, @CurrentUserId CreatedBy
					from wrkflw.Approval						wfa
						inner join wrkflw.WorkflowType			wft
							on wfa.WorkflowTypeId=wft.Id
							and wft.Code='COMP-VET'
					
					--	#2	:	create approval-evidence against which approval response is being requested
					insert [crm].[CompanyApprovalEvidence]
					(CompanyApprovalHeaderId, ActionRequestUrl, PersonId, Note, ApprovalEvidenceStatusId, IsDeleted, IsActive, Created, CreatedBy)
					output inserted.Id, inserted.CompanyApprovalHeaderId into @CompanyApprovalEvidence(Id, CompanyApprovalHeaderId)
					select distinct stah.Id StockTicketApprovalHeaderId
						, '' ActionRequestUrl
						, ap.PersonId
						, '' Note
						, 2 ApprovalEvidenceStatusId
						, 0 IsDeleted, 1 IsActive, getdate() Created, @CurrentUserId CreatedBy
					from @ApprovalPerson							ap
						cross join @CompanyApprovalHeader		stah

					--	#3	:	create evidence change trace entries
					insert [crm].[CompanyApprovalEvidenceStatusChange]
					(CompanyApprovalEvidenceId, ApprovalEvidenceStatusId, Note, SortId, IsActive, IsDeleted, Created, CreatedBy)
					select cae.Id CompanyApprovalEvidenceId, cae.ApprovalEvidenceStatusId, cae.Note, 0 SortId, 1 IsActive, 0 IsDeleted, getdate() Created, @CurrentUserId CreatedBy
					from @CompanyApprovalHeader							_cah
						inner join crm.CompanyApprovalHeader			cah
							on _cah.Id=cah.CompanyApprovalHeaderId
						inner join crm.Company							c
							on cah.CompanyId=c.Id
						inner join crm.CompanyApprovalEvidence			cae
							on cah.CompanyApprovalHeaderId=cae.CompanyApprovalHeaderId

					commit transaction

					set @Result=1
				end
		end try
		begin catch
			throw
		end catch
	end
