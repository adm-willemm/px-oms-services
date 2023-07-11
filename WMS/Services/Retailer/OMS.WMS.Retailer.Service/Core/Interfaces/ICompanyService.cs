namespace OMS.WMS.Retailer.Service.Core.Interfaces;

public interface ICompanyService
{
    Task<Company> GetCompanyById(Guid id);

    Task<Company> GetCompanyByRegistrationId(string regId);
}