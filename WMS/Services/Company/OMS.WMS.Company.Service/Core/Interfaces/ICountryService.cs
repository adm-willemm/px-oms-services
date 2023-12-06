using BuildingBlocks.Domain.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface ICountryService
{
    Task<Country> GetCountryById(int id);
    Task<IEnumerable<Country>> GetCountries();
}