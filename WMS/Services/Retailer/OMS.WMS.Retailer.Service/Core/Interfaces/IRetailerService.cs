namespace OMS.WMS.Retailer.Service.Core.Interfaces;

public interface IRetailerService
{
    Task<RetailerProfile> GetRetailerById(Guid id);
    Task<RetailerProfile> GetRetailerByRetailerId(string retailerId);
}