using OMS.WMS.Company.Data.Requests.Retailer;
using OMS.WMS.Company.Data.Requests.Retailers;

namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IRetailerService
{
    Task<Tuple<List<RetailerProfile>, int>> GetAllRetailerProfiles(int page, int pageSize, GetRetailerFilter getRetailerFilter);
    Task<RetailerProfile> GetRetailerById(Guid id);
    Task<RetailerProfile> GetRetailerByRetailerId(string retailerId);
    Task<RetailerProfile> CreateRetailerProfile(CreateRetailerProfileRequest createRetailerProfileRequest);
    Task<RetailerTeller> CreateTeller(CreateTellerRequest createTellerRequest);
    Task<RetailerTeller> GetTellerById(Guid id, Guid retailerId);
    Task<RetailerTerminal> CreateTerminal(RetailerTerminal retailerTerminal);
    Task<RetailerTerminal> GetTerminalByRetailerTellerId(Guid tellerId);
    Task<RetailerTerminal> GetTerminalByRetailerId(Guid tellerId, Guid retailerId);
    Task<RetailerTeller> GetTellerByTellerNumber(string tellerNumber);
    Task<Tuple<List<RetailerTerminal>, int>> GetRetailerTerminalsByCompanyId(Guid companyId, int page, int pageSize);
    Task<RetailerTerminal> GetTerminalByTerminalNumber(string terminalNumber);
    Task<RetailerTerminal> GetTerminalById(Guid terminalId);
    Task<bool> UpdateRetailerProfile(RetailerProfile retailerProfile);
    Task<bool> UpdateTeller(RetailerTeller teller);
    Task<Tuple<List<RetailerTeller>, int>> GetRetailerTellersByCompanyId(Guid retailerId, int page, int pageSize);
    Task<bool> UpdateTerminal(RetailerTerminal terminal);
    Task<IEnumerable<RetailerStatus>> GetAllRetailerStatus();
}