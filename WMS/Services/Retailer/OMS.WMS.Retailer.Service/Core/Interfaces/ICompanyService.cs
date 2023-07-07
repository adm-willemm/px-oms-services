namespace OMS.WMS.Retailer.Service.Core.Interfaces;

public interface ICompanyService : IAutoDependencyCore
{
    Task<Company> GetCompanyById(Guid id);

    Task<Company> GetCompanyByRegistrationId(string regId);
}