using OMS.WMS.Retailer.Data.Requests;

namespace OMS.WMS.Retailer.Service.Core.Interfaces;

public interface IRetailerService : IAutoDependencyCore
{
    Task<RetailerProfile> GetRetailerById(Guid id);
    Task<RetailerProfile> GetRetailerByRetailerId(string retailerId);
    Task<RetailerProfile> CreateRetailerProfile(CreateRetailerProfileRequest createRetailerProfileRequest);
}