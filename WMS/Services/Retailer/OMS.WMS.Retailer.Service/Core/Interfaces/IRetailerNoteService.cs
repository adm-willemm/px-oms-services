namespace OMS.WMS.Retailer.Service.Core.Interfaces;

public interface IRetailerNoteService
{
    Task<RetailerNote> GetRetailerNote(Guid retailerNoteId, Guid retailerId);
    Task<IEnumerable<RetailerNote>> GetRetailerNotesByRetailerId(Guid retailerId);
    Task<RetailerNote> CreateRetailerNote(RetailerNote retailerNote);
    Task<bool> UpdateRetailerNote(RetailerNote retailerNote);
}