namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IRetailerNoteService
{
    Task<RetailerNote> GetRetailerNote(Guid retailerNoteId, Guid retailerId);
    Task<IEnumerable<RetailerNote>> GetRetailerNotesByRetailerId(Guid retailerId);
    Task<RetailerNote> CreateRetailerNote(RetailerNote model);
    Task<bool> UpdateRetailerNote(RetailerNote model);
}