
--/*
--	procedure name	:	wrkflw.ProcessApproval
--	created			:	2024-02-23 15:15:00.100
--	author			:	willemm
--	description		:	
--		process specified stock-ticket against currently configured workflow!
--	parameters		:	@ProcessApprovalModel with following json schema:
--							> wftype		:	w/f type code, STK-TKT/COMP-VET
--							> contextid		:	companystock-ticket pk-id
--							> note			:	approver comment
--							> usrid			:	current user, the approver
--							> ahid			:	approval header pk-id
--							> aeid			:	approval evidence pk-id
--							> stsid			:	approval evidence status-id, 3-REJ\4-APP\6-CAN
--	sample usage	:	
--		exec wrkflw.ProcessApproval
--							@ProcessApprovalModel=N'{
--							  "wftype": "STK-TKT/COMP-VET",
--							  "contextid": "{company/stock-ticket id}}",
--							  "ahid": "approval header id",
--							  "aeid": "approval evidence id",
--							  "stsid": APPR\REJ,
--							  "note": "{approver comment}",
--							  "usrid": "{current user id}"
--							}'
--*/
CREATE procedure [wrkflw].[ProcessApproval](@ProcessApprovalModel nvarchar(max))
as
	begin
		set nocount on
		set xact_abort on

		begin try
			declare 
				@WFType nvarchar(40)
				, @ContextId uniqueidentifier
				, @Note nvarchar(500)
				, @CurrentUserId uniqueidentifier
				, @ApprovalHeaderId uniqueidentifier
				, @ApprovalEvidenceId uniqueidentifier
				, @ApprovalStatusId int
				, @Message nvarchar(250)
	
			select 
				@WFType=json_value(@ProcessApprovalModel, '$.wftype'),
				@ContextId=json_value(@ProcessApprovalModel, '$.contextid'),
				@Note=json_value(@ProcessApprovalModel, '$.note'),
				@CurrentUserId=json_value(@ProcessApprovalModel, '$.usrid'),
				@ApprovalHeaderId=json_value(@ProcessApprovalModel, '$.ahid'),
				@ApprovalEvidenceId=json_value(@ProcessApprovalModel, '$.aeid'),
				@ApprovalStatusId=json_value(@ProcessApprovalModel, '$.stsid')
		
			if(@ApprovalStatusId not in (3, 4))
				begin
					set @Message='Cannot process the specified approval evidence status: '+cast(@ApprovalStatusId as nvarchar(20))
					raiserror (@Message, 16, 1)
				end

			if(@WFType='STK-TKT')
				begin
					if not exists(	select ae.Id
									from wms.StockTicketApprovalHeader												ah
										inner join wms.StockTicketApprovalEvidence									ae
											on ah.StockTicketApprovalHeaderId=ae.StockTicketApprovalHeaderId
											--and ae.IsActive=1
										inner join wrkflw.ApprovalEvidenceStatus									aes
											on ae.ApprovalEvidenceStatusId=aes.Id
											and aes.IsActive=1
									where ah.StockTicketApprovalHeaderId=@ApprovalHeaderId
										and ah.StockTicketId=@ContextId)
						begin
							raiserror ('No matching evidence records to process!', 16, 1)
						end

					begin transaction

					--	#1	-	update approval evidence, process for this whole group of approvals attached to the header!
					update ae
							set 
								--	apply new approval status to inbound evidence, flag others in the group as cancelled, already processed!
								ae.ApprovalEvidenceStatusId=case when ae.Id=@ApprovalEvidenceId then @ApprovalStatusId else 6 end
								, ae.Note=case when ae.Id=@ApprovalEvidenceId then @Note else '' end
								, ae.IsActive=case when ae.Id=@ApprovalEvidenceId then 1 else 0 end
								, ae.Modified=getdate()
								, ae.ModifiedBy=@CurrentUserId
						from wms.StockTicketApprovalHeader												ah
							inner join wms.StockTicketApprovalEvidence									ae
								on ah.StockTicketApprovalHeaderId=ae.StockTicketApprovalHeaderId
								--and ae.IsActive=1
							inner join wrkflw.ApprovalEvidenceStatus									aes
								on ae.ApprovalEvidenceStatusId=aes.Id
								and aes.IsActive=1
						where ah.StockTicketApprovalHeaderId=@ApprovalHeaderId
							and ah.StockTicketId=@ContextId
			
					--	#2	-	update stock-ticket-status
					update ctxt
							set 
								--	apply configures stk-tkt-wf to-status
								ctxt.StockTicketStatusId=wf.ToStatusId
								, ctxt.Modified=getdate()
								, ctxt.ModifiedBy=@CurrentUserId
						from wms.StockTicket															ctxt
							inner join wms.StockTicketStatus											ss
								on ctxt.StockTicketStatusId=ss.Id
								and ss.IsActive=1
							-----------------------------------------------------------------------------------------------------------------
							--	hook into the stk-tkt approval process config
							-----------------------------------------------------------------------------------------------------------------
							inner join wms.StockTicketWorkflow											wf
								on ctxt.StockTicketStatusId=wf.FromStatusId
								and wf.ProcessTypeCode='APPR'
							-----------------------------------------------------------------------------------------------------------------
							--	bring approval-status/stk-tkt-status & stk-tkt-wrkflw action together
							-----------------------------------------------------------------------------------------------------------------
							left outer join (	select aes.Id EvidenceStatusId, aes.Code EvidenceStatusCode, wfa.Id ActionId, wfa.Code ActionCode, sts.Id STStatusId, sts.Code STSCode
												from wrkflw.ApprovalEvidenceStatus							aes
													inner join wms.StockTicketWorkflowAction				wfa
														on aes.Code=wfa.Code
													inner join wms.StockTicketStatus						sts
														on wfa.Code=sts.Code
												where aes.Id=@ApprovalStatusId)								ae_stwa
								on wf.StockTicketWorkflowActionId=ae_stwa.ActionId
								and ae_stwa.EvidenceStatusId=@ApprovalStatusId
						where ctxt.Id=@ContextId
		
					--	track stk-tkt status changes
					insert wms.StockTicketStatusChange
					(StockTicketId, StockTicketStatusId, SortId, IsDeleted, IsActive, Created, CreatedBy)
					select stkt.Id, stkt.StockTicketStatusId, 0 SortId, stkt.IsDeleted, stkt.IsActive, getdate(), @CurrentUserId
					from wms.StockTicket							stkt
					where stkt.Id=@ContextId

					--	create status change audit entries for above movement
					insert wms.StockTicketApprovalEvidenceChange
					(StockTicketApprovalEvidenceId, ApprovalEvidenceStatusId, Note, SortId, IsDeleted, IsActive, Created, CreatedBy)
					select ae.Id, ae.ApprovalEvidenceStatusId, ae.Note
						, 0 SortId, ae.IsDeleted, ae.IsActive, getdate() Created, @CurrentUserId CreatedBy
					from wms.StockTicketApprovalHeader													ah
						inner join wms.StockTicketApprovalEvidence										ae
							on ah.StockTicketApprovalHeaderId=ae.StockTicketApprovalHeaderId
						inner join wrkflw.ApprovalEvidenceStatus										aes
							on ae.ApprovalEvidenceStatusId=aes.Id
							and aes.IsActive=1
					where ah.StockTicketApprovalHeaderId=@ApprovalHeaderId
						and ah.StockTicketId=@ContextId
						
					commit transaction
					
					--	return modified evidence entry!
					EXEC wrkflw.GetApprovalsForUser @ids_usr_sub=@CurrentUserId , @EvidenceId=@ApprovalEvidenceId
				end
			else if(@WFType='COMP-VET')
				begin
					if not exists(	select ae.Id
									from crm.CompanyApprovalHeader													ah
										inner join crm.CompanyApprovalEvidence										ae
											on ah.CompanyApprovalHeaderId=ae.CompanyApprovalHeaderId
											--and ae.IsActive=1
										inner join wrkflw.ApprovalEvidenceStatus									aes
											on ae.ApprovalEvidenceStatusId=aes.Id
											and aes.IsActive=1
									where ah.CompanyApprovalHeaderId=@ApprovalHeaderId
										and ah.CompanyId=@ContextId)
						begin
							raiserror ('No matching evidence records to process!', 16, 1)
						end

					begin transaction

					--	#1	-	update approval evidence, process for this whole group of approvals attached to the header!
					update ae
							set 
								--	apply new approval status to inbound evidence, flag others in the group as cancelled, already processed!
								ae.ApprovalEvidenceStatusId=case when ae.Id=@ApprovalEvidenceId then @ApprovalStatusId else 6 end
								, ae.Note=case when ae.Id=@ApprovalEvidenceId then @Note else '' end
								, ae.IsActive=case when ae.Id=@ApprovalEvidenceId then 1 else 0 end
								, ae.Modified=getdate()
								, ae.ModifiedBy=@CurrentUserId
						from crm.CompanyApprovalHeader													ah
							inner join crm.CompanyApprovalEvidence										ae
								on ah.CompanyApprovalHeaderId=ae.CompanyApprovalHeaderId
								--and ae.IsActive=1
							inner join wrkflw.ApprovalEvidenceStatus									aes
								on ae.ApprovalEvidenceStatusId=aes.Id
								and aes.IsActive=1
						where ah.CompanyApprovalHeaderId=@ApprovalHeaderId
							and ah.CompanyId=@ContextId
					
					--	#2	-	update company-status
					update ctxt
							set 
								--	apply configures stk-tkt-wf to-status
								ctxt.CompanyStatusId=cw.ToStatusId
								, ctxt.Modified=getdate()
								, ctxt.ModifiedBy=@CurrentUserId
						from crm.Company																ctxt
							inner join crm.CompanyStatus												ss
								on ctxt.CompanyStatusId=ss.Id
								and ss.IsActive=1
							-----------------------------------------------------------------------------------------------------------------
							--	hook into the stk-tkt approval process config
							-----------------------------------------------------------------------------------------------------------------
							inner join crm.CompanyWorkflow												cw
								on ctxt.CompanyStatusId=cw.FromStatusId
								and cw.ProcessTypeCode='APPR'
							-----------------------------------------------------------------------------------------------------------------
							--	bring approval-status/stk-tkt-status & stk-tkt-wrkflw action together
							-----------------------------------------------------------------------------------------------------------------
							inner join (	select aes.Id EvidenceStatusId, aes.Code EvidenceStatusCode, cwa.Id ActionId, cwa.Code ActionCode
											from wrkflw.ApprovalEvidenceStatus							aes
												inner join crm.CompanyWorkflowAction					cwa
													on aes.Code=cwa.Code)								ae_stwa
								on cw.CompanyWorkflowActionId=ae_stwa.ActionId
								and ae_stwa.EvidenceStatusId=@ApprovalStatusId
						where ctxt.Id=@ContextId
					
					--	track stk-tkt status changes
					insert crm.CompanyStatusChange
					(CompanyId, CompanyStatusId, SortId, IsDeleted, IsActive, Created, CreatedBy)
					select ctxt.Id, ctxt.CompanyStatusId, 0 SortId, ctxt.IsDeleted, ctxt.IsActive, getdate(), @CurrentUserId
					from crm.Company																ctxt
					where ctxt.Id=@ContextId

					--	create status change audit entries for above movement
					insert crm.CompanyApprovalEvidenceStatusChange
					(CompanyApprovalEvidenceId, ApprovalEvidenceStatusId, Note, SortId, IsDeleted, IsActive, Created, CreatedBy)
					select ae.Id CompanyApprovalEvidenceId, ae.ApprovalEvidenceStatusId, ae.Note
						, 0 SortId, ae.IsDeleted, ae.IsActive, getdate() Created, @CurrentUserId CreatedBy
					from crm.CompanyApprovalHeader														ah
						inner join crm.CompanyApprovalEvidence											ae
							on ah.CompanyApprovalHeaderId=ae.CompanyApprovalHeaderId
						inner join wrkflw.ApprovalEvidenceStatus										aes
							on ae.ApprovalEvidenceStatusId=aes.Id
							and aes.IsActive=1
					where ah.CompanyApprovalHeaderId=@ApprovalHeaderId
						and ah.CompanyId=@ContextId

					commit transaction
					
					--	return modified evidence entry!
					exec wrkflw.GetApprovalsForUser @ids_usr_sub=@CurrentUserId , @EvidenceId=@ApprovalEvidenceId
				end
			else
				begin
					set @Message='Unsupported w/f type specified: '+@WFType
					raiserror (@Message, 16, 1)
				end
		end try
		begin catch
			throw
		end catch
	end
