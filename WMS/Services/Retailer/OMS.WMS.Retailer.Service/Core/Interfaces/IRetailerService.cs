using OMS.WMS.Retailer.Data.Requests.Retailer;

namespace OMS.WMS.Retailer.Service.Core.Interfaces;

public interface IRetailerService
{
    Task<RetailerProfile> GetRetailerById(Guid id);
    Task<RetailerProfile> GetRetailerByRetailerId(string retailerId);
    Task<RetailerProfile> CreateRetailerProfile(CreateRetailerProfileRequest createRetailerProfileRequest);
    Task<bool> CreateTeller(List<CreateTellerRequest> createTellerRequest, Guid retailerId);
    Task<bool> CreateTerminal(List<CreateTerminalRequest> createTerminalRequest, Guid retailerId);
    Task<bool> UpdateRetailerProfileStatus(int retailerStatusId, Guid retailerId);
    Task<bool> UpdateRetailerProfile(RetailerProfile retailerProfile);
}