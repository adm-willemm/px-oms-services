using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateJobCardTypeHandler : IRequestHandler<UpdateJobCardTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateJobCardTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateJobCardTypeCommand command, CancellationToken cancellationToken)
    {
        var JobCardType = await _utilityService.GetJobCardTypeById(command.model.Id);
        if (JobCardType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Job Card Type record to update!");

        command.model.Created = JobCardType.Created;
        command.model.CreatedBy = JobCardType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateJobCardType(command.model.Adapt<JobCardType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}