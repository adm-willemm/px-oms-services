using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using BuildingBlocks.Domain.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BuildingBlocks.Domain.Entities;
using OMS.WMS.Company.Service.Core.Interfaces;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class UtiltiesService : IUtilitiesService
{
    private readonly IRepositoryService<Currency> _repository;       
    public UtiltiesService(IRepositoryService<Currency> repository)
    {        
        _repository = repository;        
    }

    public async Task<IEnumerable<Currency>> GetCurrencies()
    => await _repository.GetAsync(filter: x => x.IsActive);
    
}