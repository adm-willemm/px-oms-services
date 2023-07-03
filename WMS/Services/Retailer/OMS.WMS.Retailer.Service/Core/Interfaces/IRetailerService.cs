namespace OMS.WMS.Retailer.Service.Core.Interfaces;

public interface IRetailerService
{
    Task<BuildingBlocks.Domain.Entities.RetailerEntities.Retailer> GetRetailerById(Guid id);

    Task<IEnumerable<BuildingBlocks.Domain.Entities.RetailerEntities.Retailer>> GetAllRetailersByParentRetailerId(Guid parentRetailerId);

    Task<BuildingBlocks.Domain.Entities.RetailerEntities.Retailer> GetAllRetailerByRetailerId(string retailerId);
}