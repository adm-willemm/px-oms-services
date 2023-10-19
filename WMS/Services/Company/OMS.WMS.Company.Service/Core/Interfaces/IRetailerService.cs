using OMS.WMS.Company.Data.Requests.Retailers;

namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IRetailerService
{
    Task<Tuple<List<RetailerProfile>, int>> GetAllRetailerProfiles(int page, int pageSize, GetRetailerFilter getRetailerFilter);
    Task<RetailerProfile> GetRetailerProfileById(Guid id);
    Task<RetailerProfile> GetRetailerProfileByRetailerId(string retailerId);
    Task<RetailerProfile> CreateRetailerProfile(RetailerProfile model);
    Task<RetailerTeller> CreateRetailerTeller(RetailerTeller model);
    Task<RetailerTeller> GetRetailerTellerById(Guid id, Guid retailerId);
    Task<RetailerTerminal> CreateRetailerTerminal(RetailerTerminal model);
    Task<RetailerTerminal> GetRetailerTerminalByRetailerTellerId(Guid tellerId);
    Task<RetailerTerminal> GetRetailerTerminalByRetailerId(Guid tellerId, Guid retailerId);
    Task<RetailerTeller> GetRetailerTellerByTellerNumber(string tellerNumber);
    Task<IEnumerable<RetailerTerminal>> GetRetailerTerminalsByCompanyId(Guid companyId);
    Task<RetailerTerminal> GetRetailerTerminalByTerminalNumber(string terminalNumber);
    Task<RetailerTerminal> GetRetailerTerminalById(Guid terminalId);
    Task<bool> UpdateRetailerProfile(RetailerProfile model);
    Task<bool> UpdateRetailerTeller(RetailerTeller model);
    Task<IEnumerable<RetailerTeller>> GetRetailerTellersByCompanyId(Guid retailerId);
    Task<bool> UpdateRetailerTerminal(RetailerTerminal model);
    Task<IEnumerable<RetailerStatus>> GetRetailerProfileStatuses();
}