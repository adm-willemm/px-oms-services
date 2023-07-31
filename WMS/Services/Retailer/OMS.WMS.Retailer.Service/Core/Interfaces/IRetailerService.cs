using OMS.WMS.Retailer.Data.Requests.Retailer;

namespace OMS.WMS.Retailer.Service.Core.Interfaces;

public interface IRetailerService
{
    Task<IEnumerable<RetailerProfile>> GetAllRetailerProfiles(int page, int pageSize);
    Task<RetailerProfile> GetRetailerById(Guid id);
    Task<RetailerProfile> GetRetailerByRetailerId(string retailerId);
    Task<RetailerProfile> CreateRetailerProfile(CreateRetailerProfileRequest createRetailerProfileRequest, Guid companyId);
    Task<RetailerTeller> CreateTeller(CreateTellerRequest createTellerRequest, Guid retailerId);
    Task<RetailerTerminal> CreateTerminal(CreateTerminalRequest createTerminalRequest, Guid retailerId);
    Task<RetailerTeller> GetTellerByTellerNumber(string tellerNumber);
    Task<RetailerTerminal> GetTerminalByTerminalNumber(string terminalNumber);
    Task<bool> UpdateRetailerProfile(RetailerProfile retailerProfile);
}