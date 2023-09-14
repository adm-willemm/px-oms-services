using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Utilities.Service.Models.Input;

namespace OMS.WMS.Utilities.Service.Contract
{
    public interface IDocumentManagementService
    {
        Task<SpResponse> CreateDocumentAsync(CreateDocumentInputModel model);
    }
}
