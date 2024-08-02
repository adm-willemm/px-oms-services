using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Filters;

namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IUtilitiesService
{  
    Task<IEnumerable<Currency>> GetCurrencies();

    Task<PageData<District>> GetMagisterialDistricts(PaginationModel Pagination, GetMagisterialDistrictsFilter filter, CancellationToken token = default);

    Task<IEnumerable<VATType>> GetVATTypes();

    Task<IEnumerable<B2BChannel>> GetB2BChannels();

    Task<IEnumerable<BusinessDay>> GetBusinessDays();

    Task<IEnumerable<SalesArea>> GetSalesAreas();

    Task<IEnumerable<TemplateName>> GetTemplateNames();

    Task<IEnumerable<WHTClass>> GetWHTClasses();

    Task<IEnumerable<GroupOption>> GetGroupOptions();

    Task<IEnumerable<KeyAccountOption>> GetKeyAccountOptions();
    Task<IEnumerable<TellerSST>> GetTellerSSTs();
}