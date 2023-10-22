namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.UomHandlers;
using BuildingBlocks.Domain.Entities;
using OMS.WMS.Inventory.Service.Infrastructure.Commands.UomCommands;

public class CreateUomCommandHandler : IRequestHandler<CreateUomCommand, OMSResponse>
{
    private readonly IUomService _uomService;

    public CreateUomCommandHandler(IUomService uomService)
    {
        _uomService = uomService;
    }

    public async Task<OMSResponse> Handle(CreateUomCommand command, CancellationToken cancellationToken)
    {
        var operation = await _uomService.CreateUomAsync(command.CreateUomInputModel.Adapt<UOM>());
        return OMSResponse.CreateResponse(operation);
    }
}