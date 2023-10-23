namespace OMS.WMS.Company.Service.Core.Implementation;

public class RetailerNoteService : IRetailerNoteService
{
    private readonly IRepositoryService<RetailerNote> _repositoryService;
    public RetailerNoteService(IRepositoryService<RetailerNote> repositoryService)
    {
        _repositoryService = repositoryService;
    }

    public async Task<RetailerNote> GetRetailerNote(Guid retailerNoteId, Guid retailerId)
        => await _repositoryService.GetSingleAsync(filter: x => x.Id == retailerNoteId && x.RetailerId == retailerId);

    public async Task<RetailerNote> CreateRetailerNote(RetailerNote model)
        => await _repositoryService.InsertAsync(model);

    public async Task<IEnumerable<RetailerNote>> GetRetailerNotesByRetailerId(Guid retailerId)
        => await _repositoryService.GetAsync(filter: x => x.RetailerId == retailerId && x.IsActive);

    public async Task<bool> UpdateRetailerNote(RetailerNote model)
        => await _repositoryService.UpdateAsync(model);
}