namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.UomHandlers;
using BuildingBlocks.Domain.Entities;
using OMS.WMS.Inventory.Service.Infrastructure.Commands.UomCommands;

public class UpdateUomCommandHandler : IRequestHandler<UpdateUomCommand, OMSResponse>
{
    private readonly IUomService _uomService;

    public UpdateUomCommandHandler(IUomService uomService)
    {
        _uomService = uomService;
    }

    public async Task<OMSResponse> Handle(UpdateUomCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var existingUom = context.Items["uom"];

        if (existingUom.IsNotNull())
        {
            var mappedUom = command.UpdateUomInputModel.Adapt((UOM)existingUom);

            operation = await _uomService.UpdateUomAsync(mappedUom);
        }
        return OMSResponse.UpdateResponse(operation);
    }
}