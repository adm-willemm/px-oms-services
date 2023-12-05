
namespace OMS.WMS.Utilities.Service.Contract;

public interface IDocumentManagementService
{
    Task<SpResponse> CreateDocumentAsync(CreateDocumentInputModel model);
}
