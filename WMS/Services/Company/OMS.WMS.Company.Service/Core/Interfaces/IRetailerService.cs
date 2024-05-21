using BuildingBlocks.Domain.Models;
using OMS.WMS.Company.Data.Filters;
using OMS.WMS.Company.Data.Responses.Retailers;
using System.ComponentModel;

namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IRetailerService
{
    Task<Tuple<List<RetailerProfile>, int>> GetAllRetailerProfiles(int page, int pageSize, GetRetailerProfileFilter filter);
    Task<RetailerProfile> GetRetailerProfileById(Guid id);
    Task<RetailerProfile> GetRetailerProfileByRetailerId(string retailerId);
    Task<RetailerProfile> CreateRetailerProfile(RetailerProfile model);
    Task<RetailerTeller> CreateRetailerTeller(RetailerTeller model);
    Task<RetailerTeller> GetRetailerTellerById(Guid id, Guid retailerId);
    Task<RetailerTerminal> CreateRetailerTerminal(RetailerTerminal model);
    Task<RetailerTerminal> GetRetailerTerminalByRetailerTellerId(Guid tellerId);
    Task<RetailerTerminal> GetRetailerTerminalByRetailerId(Guid tellerId, Guid retailerId);
    Task<RetailerTeller> GetRetailerTellerByTellerNumber(string tellerNumber);
    Task<PageData<RetailerTerminal>> GetRetailerTerminalsByCompanyId(Guid companyId, int page, int pageSize);
    Task<RetailerTerminal> GetRetailerTerminalByTerminalNumber(string terminalNumber);
    Task<RetailerTerminal> GetRetailerTerminalById(Guid terminalId);
    Task<bool> UpdateRetailerProfile(RetailerProfile model);
    Task<bool> UpdateRetailerTeller(RetailerTeller model);
    Task<PageData<RetailerTeller>> GetRetailerTellersByCompanyId(Guid retailerId, int page, int pageSize);
    Task<bool> UpdateRetailerTerminal(RetailerTerminal model);
    Task<IEnumerable<RetailerStatus>> GetRetailerProfileStatuses();
    Task<IEnumerable<ITCRiskType>> GetITCRiskTypes();
    Task<IEnumerable<OnlineType>> GetOnlineTypes();
    Task<IEnumerable<CashingType>> GetCashingTypes();

    Task<RetailerTeller> GetRetailerTellerById(Guid id);

    Task<PageData<RetailerTerminal>> GetAllRetailerTerminals(PaginationModel Pagination, Data.Filters.GetRetailerTerminalsFilter filter, CancellationToken token = default);
    Task<PageData<RetailerTeller>> GetAllRetailerTellers(PaginationModel Pagination, Data.Filters.GetRetailerTellersFilter filter, CancellationToken token = default);

    Task<RetailerTerminalTellerCountResponse> GetRetailerTerminalTellerCountByCompanyId(Guid companyId);

    Task<RetailerProfileAudit> GetRetailerProfileAuditByIdAndVersionId(Guid id, int versionId);
}