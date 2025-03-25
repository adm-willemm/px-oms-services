using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class CountryService : ICountryService
{
    private readonly IRepositoryService<Country> _countryRepository;
    private readonly OMSWMSDbContext _context;
    public CountryService(IRepositoryService<Country> CountryRepository, OMSWMSDbContext context)
    {
        _countryRepository = CountryRepository;
        _context = context;
    }

    public async Task<Country> GetCountryById(int CountryId)
        => await _countryRepository.GetSingleAsync(filter: x => x.Id == CountryId);

    public async Task<IEnumerable<Country>> GetCountries()
   => await _countryRepository.GetAsync(filter: e => e.IsActive);

}
