
namespace OMS.WMS.Company.Service.Command.Suppliers;

public record UpdateSupplierCommand(BuildingBlocks.Domain.Models.SupplierDto model) : IRequest<OMSResponse>;