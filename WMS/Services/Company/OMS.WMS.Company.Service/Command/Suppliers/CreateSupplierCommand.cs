
namespace OMS.WMS.Company.Service.Command.Suppliers;

public record CreateSupplierCommand(BuildingBlocks.Domain.Models.CompanyDto model) : IRequest<OMSResponse>;