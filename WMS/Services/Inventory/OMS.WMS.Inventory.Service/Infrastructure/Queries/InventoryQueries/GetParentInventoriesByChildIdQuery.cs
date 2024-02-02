using OMS.WMS.Inventory.Service.Models;
using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;

public record GetParentInventoriesByChildIdQuery(Guid childProductId) : IRequest<OMSResponse> { }
