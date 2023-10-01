namespace OMS.WMS.Retailer.Service.Core.Interfaces;

public interface ICompanyUtilityService
{
    Task<IEnumerable<Title>> GetTitle();
    Task<IEnumerable<Gender>> GetGender();
    Task<IEnumerable<Designation>> GetDesignation();
    Task<IEnumerable<Route>> GetRoutes();
}