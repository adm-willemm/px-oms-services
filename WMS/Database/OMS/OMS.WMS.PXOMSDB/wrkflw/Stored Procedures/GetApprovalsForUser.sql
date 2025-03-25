--/*
--	procedure name	:	wrkflw.GetApprovalsForUser
--	created			:	2024-02-23 15:15:00.100
--	author			:	willemm
--	description		:	
--		collect approvals requiring action from the specified user-sub-id
--		nb!	usr-sub MUST belong to the appropriate role wiht the necessary claims below:
--					>	ith.oms.claims.crm.comp.approve
--					>	ith.oms.claims.stktkt.approve
--	parameters		:	@ids_usr_sub
--	sample usage	:	
--		exec wrkflw.GetApprovalsForUser @ids_usr_sub=N'{ids_usr_sub_here}'
--*/
CREATE procedure [wrkflw].[GetApprovalsForUser](@ids_usr_sub uniqueidentifier, @EvidenceId uniqueidentifier=null)
as
	begin
		select 
			cast(upper(p.ids_usr_sub) as uniqueidentifier) ids_usr_sub
			, wft.Id WorkflowTypeId, wft.Code WorkflowTypeCode, wft.Description WorkflowTypeDesc
			, ae.CompanyApprovalHeaderId ApprovalHeaderId
			, ah.CompanyId ContextId
			, case when rp.CompanyId is null then ctxt.CompanyName else '('+ctxt.CompanyName+rp.RetailerId+')' end ContextDesc
			, ae.PersonId
			, ae.Id EvidenceId
			, '/companies/'+lower(cast(ctxt.Id as nvarchar(64)))+'/details' ActionRequestUrl
			, ae.Note
			, ae.IsActive
			, ae.ApprovalEvidenceStatusId, aes.Code ApprovalEvidenceStatusCode, aes.Description ApprovalEvidenceStatusDesc
		--delete d 
		from wrkflw.Approval															app
			inner join crm.CompanyApprovalHeader										ah
				on app.Id=ah.ApprovalId
				and ah.IsActive=1
			inner join crm.CompanyApprovalEvidence										ae
				on ah.CompanyApprovalHeaderId=ae.CompanyApprovalHeaderId
				and ae.IsActive=1
				and (@EvidenceId is null or (ae.Id=@EvidenceId))
			inner join wrkflw.ApprovalEvidenceStatus									aes
				on ae.ApprovalEvidenceStatusId=aes.Id
			-------------------------------------------------------------------------------------------------------------------------
			inner join wrkflw.WorkflowType												wft
				on app.WorkflowTypeId=wft.Id
				and wft.IsActive=1
			-------------------------------------------------------------------------------------------------------------------------
			inner join crm.Person														p
				on ae.PersonId=p.Id
			inner join dbo.ids_user_role_claims											ids_claim
				on p.ids_usr_sub=ids_claim.UserId
				and (ids_claim.ClaimType='ith.oms.claims.crm.comp.approve'
				and ids_claim.ClaimValue='true')
			-------------------------------------------------------------------------------------------------------------------------
			inner join crm.Company														ctxt
				on ah.CompanyId=ctxt.Id
			left outer join crm.RetailerProfile											rp
				on ctxt.Id=rp.CompanyId
		where p.ids_usr_sub=@ids_usr_sub
			and datediff(day, ae.Created, getdate())<=7	
		union 
		select cast(upper(p.ids_usr_sub) as uniqueidentifier) ids_usr_sub
			, wft.Id WorkflowTypeId, wft.Code WorkflowTypeCode, wft.Description WorkflowTypeDesc
			, ae.StockTicketApprovalHeaderId ApprovalHeaderId
			, ah.StockTicketId ContextId
			, ctxt.[Description] ContextDesc
			, ae.PersonId
			, ae.Id EvidenceId
			, '/stock-tickets/'+lower(cast(ctxt.Id as nvarchar(64)))+'/details' ActionRequestUrl
			, ae.Note
			, ae.IsActive
			, ae.ApprovalEvidenceStatusId, aes.Code ApprovalEvidenceStatusCode, aes.Description ApprovalEvidenceStatusDesc
		--delete d 
		from wrkflw.Approval															app
			inner join wms.StockTicketApprovalHeader									ah
				on app.Id=ah.ApprovalId
				and ah.IsActive=1
			inner join wms.StockTicketApprovalEvidence									ae
				on ah.StockTicketApprovalHeaderId=ae.StockTicketApprovalHeaderId
				and ae.IsActive=1
				and (@EvidenceId is null or (ae.Id=@EvidenceId))
			inner join wrkflw.ApprovalEvidenceStatus									aes
				on ae.ApprovalEvidenceStatusId=aes.Id
			-------------------------------------------------------------------------------------------------------------------------
			inner join wrkflw.WorkflowType												wft
				on app.WorkflowTypeId=wft.Id
				and wft.IsActive=1
			-------------------------------------------------------------------------------------------------------------------------
			inner join crm.Person														p
				on ae.PersonId=p.Id
			inner join dbo.ids_user_role_claims											ids_claim
				on p.ids_usr_sub=ids_claim.UserId
				and (ids_claim.ClaimType='ith.oms.claims.stktkt.approve'
					and ids_claim.ClaimValue='true')
			-------------------------------------------------------------------------------------------------------------------------
			inner join wms.StockTicket													ctxt
				on ah.StockTicketId=ctxt.Id
			left outer join crm.RetailerProfile											rp
				on ctxt.Id=rp.CompanyId
		where p.ids_usr_sub=@ids_usr_sub
			and datediff(day, ae.Created, getdate())<=7	
	end
