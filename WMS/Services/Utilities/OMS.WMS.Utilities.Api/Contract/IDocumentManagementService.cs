using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Utilities.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.Utilities.Api.Contract
{
    public interface IDocumentManagementService
    {
        Task<SpResponse> CreateDocumentAsync(CreateDocumentInputModel model);
    }
}
