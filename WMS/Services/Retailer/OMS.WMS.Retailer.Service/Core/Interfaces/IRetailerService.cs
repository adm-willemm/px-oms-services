using OMS.WMS.Retailer.Data.Requests.Retailer;
using OMS.WMS.Retailer.Data.Requests.Retailers;

namespace OMS.WMS.Retailer.Service.Core.Interfaces;

public interface IRetailerService
{
    Task<IEnumerable<RetailerProfile>> GetAllRetailerProfiles(int page, int pageSize, GetRetailerFilter getRetailerFilter);
    Task<RetailerProfile> GetRetailerById(Guid id);
    Task<RetailerProfile> GetRetailerByRetailerId(string retailerId);
    Task<RetailerProfile> CreateRetailerProfile(CreateRetailerProfileRequest createRetailerProfileRequest, Guid companyId);
    Task<RetailerTeller> CreateTeller(CreateTellerRequest createTellerRequest, Guid retailerId);
    Task<RetailerTeller> GetTellerById(Guid id, Guid retailerId);
    Task<RetailerTerminal> CreateTerminal(RetailerTerminal retailerTerminal);
    Task<RetailerTerminal> GetTerminalByRetailerTellerId(Guid tellerId);
    Task<RetailerTerminal> GetTerminalByRetailerId(Guid tellerId, Guid retailerId);
    Task<RetailerTeller> GetTellerByTellerNumber(string tellerNumber);
    Task<RetailerTerminal> GetTerminalByTerminalNumber(string terminalNumber);
    Task<bool> UpdateRetailerProfile(RetailerProfile retailerProfile);
    Task<bool> UpdateTeller(RetailerTeller teller);
    Task<bool> UpdateTerminal(RetailerTerminal terminal);
    Task<IEnumerable<RetailerTeller>> GetRetailerTellersByRetailerId(Guid retailerId);
}