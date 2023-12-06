using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IUtilitiesService
{  
    Task<IEnumerable<Currency>> GetCurrencies();
}