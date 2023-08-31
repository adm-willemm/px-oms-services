namespace OMS.WMS.Retailer.Service.Core.Implementation;

public class RetailerNoteService : IRetailerNoteService
{
    private readonly IRepositoryService<RetailerNote> _repositoryService;
    public RetailerNoteService(IRepositoryService<RetailerNote> repositoryService)
    {
        _repositoryService = repositoryService;
    }

    public async Task<RetailerNote> GetRetailerNote(Guid retailerNoteId, Guid retailerId)
    => await _repositoryService.GetAsync(x => x.Id == retailerNoteId && x.RetailerId == retailerId);

    public async Task<RetailerNote> CreateRetailerNote(RetailerNote retailerNote)
    => await _repositoryService.InsertAsync(retailerNote);

    public async Task<IEnumerable<RetailerNote>> GetRetailerNotesByRetailerId(Guid retailerId)
    => await _repositoryService.GetAllAsync(x => x.RetailerId == retailerId && x.IsActive);

    public async Task<bool> UpdateRetailerNote(RetailerNote retailerNote)
    => await _repositoryService.UpdateAsync(retailerNote);
}