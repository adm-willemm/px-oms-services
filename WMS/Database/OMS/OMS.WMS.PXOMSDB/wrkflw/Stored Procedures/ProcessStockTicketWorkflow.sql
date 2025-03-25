


/*
	procedure name	:	wrkflw.ProcessStockTicketWorkflow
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
		exec wrkflw.ProcessStockTicketWorkflow
							@ProcessWorkflowModel=N'{
							  "contextid": {stock-ticket-id},
							  "usrid": {current-user-id},
							  "wfactid": {see w/f actions},
							  "act-model": {
								...
							  }
							}'
*/
CREATE   procedure [wrkflw].[ProcessStockTicketWorkflow](@ProcessWorkflowModel nvarchar(max))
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
			@StockTicketId uniqueidentifier
			, @CurrentUserId uniqueidentifier
			, @WFActionId int
			, @CurrentStatusId int
			, @CurrentTypeId int
			, @ToStatusId int
			, @RequireApproval bit
			, @WriteTransaction bit
			
		select 
			@StockTicketId=json_value(@ProcessWorkflowModel, '$.contextid'),
			@CurrentUserId=json_value(@ProcessWorkflowModel, '$.usrid'),
			@WFActionId=json_value(@ProcessWorkflowModel, '$.wfactid')
			
		if not exists(	select stw.Id
						from wms.StockTicket									stkt
							inner join wms.StockTicketWorkflow					stw
								on stkt.StockTicketTypeId=stw.NoteTypeId
								and stkt.StockTicketStatusId=stw.FromStatusId
								and stw.StockTicketWorkflowActionId=@WFActionId
						where stkt.Id=@StockTicketId)
			begin
				select 1 ResultId, 'NO-WRKFLW' Code, 'No available workflow steps to process this stock-ticket against!' [Description]
			end
		else
			begin
				begin try
					begin transaction

					select 
						@CurrentStatusId=stkt.StockTicketStatusId
						, @CurrentTypeId=stkt.StockTicketTypeId
					from wms.StockTicket							stkt
					where stkt.Id=@StockTicketId
		
					select 
						@ToStatusId=ToStatusId
						, @RequireApproval=RequireApproval
						, @WriteTransaction=WriteTransaction
					from wms.StockTicketWorkflow					stw
					where stw.FromStatusId=@CurrentStatusId
						and NoteTypeId=@CurrentTypeId
						and StockTicketWorkflowActionId=@WFActionId

					if not exists (select stsc.Id from wms.StockTicketStatusChange stsc where stsc.StockTicketId=@StockTicketId)
						begin
							insert into wms.StockTicketStatusChange(StockTicketId, StockTicketStatusId, CreatedBy, IsActive, SortId, IsDeleted)
							values(@StockTicketId, @CurrentStatusId, @CurrentUserId, 1, 0, 0);
						end

					update stkt
							set stkt.StockTicketStatusId=@ToStatusId
								, stkt.Modified=getdate()
								, stkt.ModifiedBy=@CurrentUserId
						from wms.StockTicket							stkt
						where stkt.Id=@StockTicketId

					insert into wms.StockTicketStatusChange(StockTicketId, StockTicketStatusId, CreatedBy, IsActive, SortId, IsDeleted)
					values(@StockTicketId, @ToStatusId, @CurrentUserId, 1, 0, 0)
					
					if (@RequireApproval=1)
						begin
							--	submit for approval
							declare @SubmissionResponse int 

							exec wrkflw.SubmitStockTicketForApproval @StockTicketId, @CurrentUserId, @SubmissionResponse output
					
							if(@SubmissionResponse<=0)
								begin
									raiserror ('Unexpected result while submitting this Stock-Ticket for Approval!', 16, 1)
								end
						end
					--else
					--	--	precautionary measure: nested in "else" because we dont write transaction on approval submission!
					--	begin
					--		--	NB! write stock-transactions here!
					--		if (@WriteTransaction=1)
					--			begin
					--				declare @WriteTxnResponse int 
					--				exec wrkflw.WriteStockTicketTransactions @StockTicketId, @CurrentUserId, @WriteTxnResponse output
					--				if(@WriteTxnResponse<=0)
					--					begin
					--						raiserror ('Unexpected result while writing Stock-Ticket transaction!', 16, 1)
					--					end
					--			end
					--	end
					
					--	no errors... then success!
					insert into @ResponseModel (ResultId, Code, Description)
					values (1, 'SUCC', 'Applying specified Workflow-Action was successful!')

					commit transaction;

					SELECT ResultId, Code, [Description] FROM @ResponseModel
				end try
				begin catch
					throw
				end catch
			end
end
