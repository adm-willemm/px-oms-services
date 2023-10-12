//using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;

//namespace OMS.WMS.JobCardManagement.Service.Infrastructure.Handlers.JobCard;
//using BuildingBlocks.Domain.Entities;

//public class AssignJobCardToUserCommandHandler : IRequestHandler<AssignJobCardToUserCommand, OMSResponse>
//{
//    private readonly IJobCardService _crmJobCardService;

//    public AssignJobCardToUserCommandHandler(IJobCardService crmJobCardService)
//    {
//        _crmJobCardService = crmJobCardService;
//    }

//    public async Task<OMSResponse> Handle(AssignJobCardToUserCommand command, CancellationToken cancellationToken)
//    {
//        SpResponse operation = new();
//        HttpContext context = HttpContextHelper.Current;

//        var caseAssgnInput = command.Model;
//        var existingJobCard = context.Items["crmJobCard"];

//        if (existingJobCard.IsNotNull())
//        {
//            var castedJobCard = (JobCard)existingJobCard;

//            var existingAssgn = await _crmJobCardService.GetJobCardAssignedToUserAsync(caseAssgnInput.JobCardId);

//            castedJobCard.CRMJobCardAssignedToUser = new CRMJobCardAssignedToUser
//            {
//                CRMJobCardId = caseAssgnInput.JobCardId,
//                PersonId = caseAssgnInput.AssignToUserId
//            };

//            var statusChange = new CRMJobCardStatusChange
//            {
//                IsActive = true,
//                CRMJobCardId = caseAssgnInput.JobCardId,
//                CRMJobCardStatusId = castedJobCard.CRMJobCardStatusId,
//                Comment = caseAssgnInput.Comment,
//                Created = caseAssgnInput.ActionDate,
//                CreatedBy = caseAssgnInput.ActionBy,
//                IsDeleted = false
//            };

//            if (existingAssgn.IsNotNull())
//            {
//                if (castedJobCard.CRMJobCardStatusId == (int)JobCardStatusEnum.ReAssign)
//                {
//                    castedJobCard.CRMJobCardStatusChanges.Add(statusChange);
//                    operation = await _crmJobCardService.UpdateJobCardAssignedToUserAsync(caseAssgnInput.Adapt(existingAssgn), castedJobCard);
//                }
//                else
//                {
//                    castedJobCard.CRMJobCardStatusId = (int)JobCardStatusEnum.ReAssign;
//                    castedJobCard.CRMJobCardStatusChanges.Add(statusChange);
//                    castedJobCard.CurrentStatusId = castedJobCard.CRMJobCardStatusId;
//                    operation = await _crmJobCardService.UpdateJobCardAsync(castedJobCard);
//                }
//            }
//            else
//            {
//                castedJobCard.CRMJobCardStatusId = (int)JobCardStatusEnum.Assigned;
//                castedJobCard.CRMJobCardStatusChanges.Add(statusChange);
//                castedJobCard.CurrentStatusId = castedJobCard.CRMJobCardStatusId;
//                operation = await _crmJobCardService.UpdateJobCardAsync(castedJobCard);
//            }
//            operation.Message = "JobCard Successfully Assigned to User";
//        } 
//        return OMSResponse.UpdateResponse(operation);
//    }
//}

