
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Request;

namespace OMS.WMS.Utilities.Service.Services;

public interface IPersonAccessService
{
    //  get list of active persons who belong to one of the ithuba companies!
    Task<PageData<BuildingBlocks.Domain.Entities.Person>> GetPersons(BuildingBlocks.Domain.Models.Request.GetPersonsRequest request, CancellationToken token = default);
    Task<bool> UpdatePersonSub(UpdatePersonSubRequest request, CancellationToken token = default);
    Task<PageData<AccessLookUpModel>> GetAccessListForPerson(GetPersonAccessListRequest request, CancellationToken token = default);
    Task<bool> ModifyPersonAccessAsync(Models.PersonAccessModifyRequest request, CancellationToken token = default);

    Task<IEnumerable<RoleClaimDto>> GetRoleClaims(List<string> roleName, string connectionString);
}
