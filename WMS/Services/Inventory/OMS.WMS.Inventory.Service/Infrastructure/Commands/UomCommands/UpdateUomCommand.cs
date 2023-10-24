using BuildingBlocks.Domain.Models;

namespace OMS.WMS.Inventory.Service.Infrastructure.Commands.UomCommands;

public class UpdateUomCommand : IRequest<OMSResponse>
{
    public UOMDto UpdateUomInputModel { get; }

    public UpdateUomCommand(UOMDto model)
    {
        UpdateUomInputModel = model;
    }
}
