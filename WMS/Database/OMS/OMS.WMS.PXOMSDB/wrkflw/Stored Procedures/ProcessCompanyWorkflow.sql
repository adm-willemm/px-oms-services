
/*
	procedure name	:	wrkflw.ProcessCompanyWorkflow
	created			:	2024-02-23 15:15:00.100
	author			:	willemm
	description		:	
		process specified stock-ticket against currently configured workflow!
	parameters		:	
		@ProcessWorkflowModel with following json schema:
							> stid	:	stock-ticket-id
							> usrid	:	currently logged on user-id
							> actid	:	requested workflow-action-id, see master table for available actions
							> model	:	optional, extended workflow model
	sample usage	:	
		exec wrkflw.ProcessCompanyWorkflow
							@ProcessWorkflowModel=N'{
							  "contextid": {company-id},
							  "usrid": {current-user-id},
							  "wfactid": {see w/f actions},
							  "act-model": {
								...
							  }
							}'
*/
CREATE   procedure [wrkflw].[ProcessCompanyWorkflow](@ProcessWorkflowModel nvarchar(max))
as
	begin
		set nocount on
		set xact_abort on
		
		declare @ResponseModel table (
			ResultId int,
			Code nvarchar(50),
			Description nvarchar(MAX)
		)

		declare 
			@CompanyId uniqueidentifier
			, @CurrentUserId uniqueidentifier
			, @WFActionId int
			, @CurrentStatusId int
			, @ToStatusId int
			, @RequireApproval bit

		select 
			@CompanyId=json_value(@ProcessWorkflowModel, '$.contextid'),
			@CurrentUserId=json_value(@ProcessWorkflowModel, '$.usrid'),
			@WFActionId=json_value(@ProcessWorkflowModel, '$.wfactid')
		
		if not exists(	select cw.Id
						from crm.Company										c
							inner join [crm].[CompanyWorkflow]					cw
								on c.CompanyStatusId=cw.FromStatusId
								and cw.CompanyWorkflowActionId=@WFActionId
						where c.Id=@CompanyId)
			begin
				select 1 ResultId, 'NO-WRKFLW' Code, 'No available workflow steps to process this company against!' [Description]
			end
		else
			begin
				begin try
					begin transaction

					select @CurrentStatusId=CompanyStatusId
					from crm.Company
					where Id=@CompanyId
					
					select @ToStatusId=ToStatusId
						, @RequireApproval=RequireApproval
					from [crm].[CompanyWorkflow]
					where FromStatusId=@CurrentStatusId
					  and CompanyWorkflowActionId=@WFActionId
					  and ProcessTypeCode='COMP-VETTING'

					-- check for first status-change entry
					if not exists (select d.Id from crm.CompanyStatusChange	d where CompanyId=@CompanyId)
					begin
						insert into crm.CompanyStatusChange (CompanyId, CompanyStatusId, CreatedBy, IsActive, SortId, IsDeleted)
						values (@CompanyId, @CurrentStatusId, @CurrentUserId, 1, 0, 0)
					end

					-- apply next w/f step
					update crm.Company
							set CompanyStatusId=@ToStatusId, Modified=GETDATE(), ModifiedBy=@CurrentUserId
						where Id=@CompanyId

					-- create status-change entry
					insert into crm.CompanyStatusChange (CompanyId, CompanyStatusId, CreatedBy, IsActive, SortId, IsDeleted)
					values (@CompanyId, @ToStatusId, @CurrentUserId, 1, 0, 0)
			
					if (@RequireApproval=1)
						begin
							--	submit for approval
							declare @SubmissionResponse int 

							exec wrkflw.SubmitCompanyForApproval @CompanyId, @CurrentUserId, @SubmissionResponse output
					
							if(@SubmissionResponse<=0)
								begin
									raiserror ('Unexpected result while submitting this Company for Approval!', 16, 1)
								end
							else
								begin
									insert into @ResponseModel (ResultId, Code, Description)
									values (@SubmissionResponse, 'APPR-SUB', 'Successfully submitted for Approval!')
								end
						end
					else
						begin
							insert into @ResponseModel (ResultId, Code, Description)
							values (1, 'SUCC', 'Applying specified Workflow-Action was successful!')
						end

					commit transaction

					SELECT ResultId, Code, [Description] FROM @ResponseModel
				end try
				begin catch
					throw
				end catch
			end
	end
