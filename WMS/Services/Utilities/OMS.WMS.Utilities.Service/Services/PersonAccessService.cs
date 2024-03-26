
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Expressions;
using System.Xml;
using System.Xml.Serialization;

namespace OMS.WMS.Utilities.Service.Services;

using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Request;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Utilities.Service.Models;
using Microsoft.Data.SqlClient;
using Entities = BuildingBlocks.Domain.Entities;
using Filters = BuildingBlocks.Domain.Filters;

public class PersonAccessService : IPersonAccessService
{
    private readonly Data.OMSWMSDbContext _context;
    private readonly IRepositoryService<Person> _personRepository;
    public PersonAccessService(Data.OMSWMSDbContext context, IRepositoryService<Person> persRepo)
    {
        _context = context;
        _personRepository = persRepo;
    }

    # region paged person search implementation
    public async Task<PageData<Person>> GetPersons(BuildingBlocks.Domain.Models.Request.GetPersonsRequest request, CancellationToken token = default)
    {
        Expression<Func<Entities.Person, bool>> query_filter = BuildFilterParams(request.Filter);
        return await _personRepository.GetPagedAsync(
                                            request.Pagination, query_filter,
                                            query => query.ExtendPersonsIncludes(),
                                            request.Pagination.SortBy, token);
    }
    private static Expression<Func<Entities.Person, bool>> BuildFilterParams(Filters.GetPersonsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        filter.TryMatch = filter.TryMatch.ToLower().Trim();
        Expression<Func<Entities.Person, bool>> predicate = e => true;

        predicate = predicate.And(e => !e.IsDeleted);

        if (filter.CompanyId.Length > 0 && filter.CompanyId.All(e => !e.Equals(Guid.Empty)))
        {
            predicate = predicate.And(e => e.Companies.All(c => filter.CompanyId.Contains(c.Id)));
        }

        if (!string.IsNullOrEmpty(filter.FirstName))
        {
            predicate = predicate.And(e => e.FirstName.Contains(filter.FirstName));
        }
        if (!string.IsNullOrEmpty(filter.Surname))
        {
            predicate = predicate.And(e => e.Surname.Contains(filter.Surname));
        }
        if (!string.IsNullOrEmpty(filter.EmployeeNumber))
        {
            predicate = predicate.And(e => e.EmployeeNumber.Contains(filter.EmployeeNumber));
        }
        if (!string.IsNullOrEmpty(filter.IDNumber))
        {
            predicate = predicate.And(e => e.IDNumber.Contains(filter.IDNumber));
        }
        if (!string.IsNullOrEmpty(filter.CompanyName))
        {
            predicate = predicate.And(e => e.Companies.Any(cp => cp.CompanyName.Contains(filter.CompanyName)));
        }

        if (!string.IsNullOrEmpty(filter.OtherName))
        {
            predicate = predicate.And(e => e.OtherName.Contains(filter.OtherName));
        }

        if (filter.IsActive.HasValue && filter.IsActive.Value != null)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (!string.IsNullOrEmpty(filter.PassportNumber))
        {
            predicate = predicate.And(e => e.PassportNumber.Contains(filter.PassportNumber));
        }

        if (!string.IsNullOrEmpty(filter.Department))
        {
            predicate = predicate.And(e => e.Department.Contains(filter.Department));
        }


        if (filter.DesignationId.HasValue && filter.DesignationId.Value > 0)
        {
            predicate = predicate.And(e => e.DesignationId == filter.DesignationId.Value);
        }

        if (filter.GenderId.HasValue && filter.GenderId.Value > 0)
        {
            predicate = predicate.And(e => e.GenderId == filter.GenderId.Value);
        }

        if (filter.TitleId.HasValue && filter.TitleId.Value > 0)
        {
            predicate = predicate.And(e => e.TitleId == filter.TitleId.Value);
        }

        if (filter.DateOfBirth != null)
        {
            predicate = predicate.And(e => e.DOB >= filter.DateOfBirth & e.DOB <= filter.DateOfBirth);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e => 
                                e.FirstName.ToLower().Contains(filter.TryMatch) ||
                                e.Surname.ToLower().Contains(filter.TryMatch) ||
                                e.EmployeeNumber.ToLower().Contains(filter.TryMatch) ||
                                e.IDNumber.ToLower().Contains(filter.TryMatch) ||
                                e.OtherName.ToLower().Contains(filter.TryMatch) ||
                                e.PassportNumber.ToLower().Contains(filter.TryMatch));
        }

        return predicate;
    }
    #endregion

    public async Task<bool> UpdatePersonSub(UpdatePersonSubRequest request, CancellationToken token = default)
    {
        var instance = await _context.People.SingleAsync(e => e.Id == request.PersonId, token);
        instance.ids_usr_sub = request.SubId;
        instance.Modified = DateTimeOffset.Now;
        instance.ModifiedBy = request.CurrentUserId;

        return (await _context.SaveChangesAsync(token)) == 1 ? true : false;
    }
    public async Task<PageData<AccessLookUpModel>> GetAccessListForPerson(GetPersonAccessListRequest request, CancellationToken token = default)
    {
        switch (request.Type)
        {
            case "company":
                {
                    var query = _context.Companies
                                                .Where(e => e.PersonCompanyAccess.Any(pca => pca.Id == request.Filter.PersonId))
                                                .Include(e => e.RetailerProfile)
                                                .Include(e => e.PersonCompanyAccess)
                                                .AsQueryable();

                    if (request.Filter.MustApplyFilter())
                    {
                        if (!string.IsNullOrWhiteSpace(request.Filter.TryMatch))
                        {
                            var tryMatchLower = request.Filter.TryMatch.ToLower().Trim();
                            query = query.Where(e =>
                                                    e.Code.ToLower().Contains(tryMatchLower) ||
                                                    e.CompanyName.ToLower().Contains(tryMatchLower) ||
                                                    (e.RetailerProfile != null && e.RetailerProfile.RetailerId == tryMatchLower));
                        }
                    }

                    var recordCount = query.Count();
                    query = query.ExtendOrderBy(request.Pagination.SortBy).ExtendPagination(request.Pagination);

                    var data = await query.Select(e =>
                                            new AccessLookUpModel
                                            {
                                                Key = e.Id,
                                                Code = e.Code,
                                                Description = $"{e.CompanyName.Trim()}{(e.RetailerProfile != null ? ("(" + e.RetailerProfile.RetailerId.Trim() + ")") : "")}"
                                            }).ToListAsync();

                    return new PageData<AccessLookUpModel> { TotalCount = recordCount, EntityData = data };
                }

            case "warehouse":
                {
                    var query = _context.Warehouses
                                                .Where(e => e.PersonWarehouseAccess.Any(pwa => pwa.Id == request.Filter.PersonId))
                                                .Include(e => e.PersonWarehouseAccess)
                                                .AsQueryable();

                    if (request.Filter.MustApplyFilter())
                    {
                        if (!string.IsNullOrWhiteSpace(request.Filter.TryMatch))
                        {
                            var tryMatchLower = request.Filter.TryMatch.ToLower().Trim();
                            query = query.Where(e =>
                                                    e.Code.ToLower().Contains(tryMatchLower) ||
                                                    e.Description.ToLower().Contains(tryMatchLower));
                        }
                    }

                    var recordCount = query.Count();
                    query = query.ExtendOrderBy(request.Pagination.SortBy).ExtendPagination(request.Pagination);

                    var data = await query.Select(e =>
                                            new AccessLookUpModel
                                            {
                                                Key = e.Id,
                                                Code = e.Code,
                                                Description = e.Description.Trim()
                                            }).ToListAsync();

                    return new PageData<AccessLookUpModel> { TotalCount = recordCount, EntityData = data };
                }

            default:
                throw new NotSupportedException($"Unsupported access type: {request.Type}");
        }
    }

    public async Task<bool> ModifyPersonAccessAsync(Models.PersonAccessModifyRequest request, CancellationToken token = default)
    {
        var accessList = System.Text.Json.JsonSerializer.Serialize(request.Adapt<PersonAccessRequestJsonModel>());
        var resultParameter = new SqlParameter("@Result", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output,
            Value = 0
        };

        try
        {
            await _context.Database.ExecuteSqlInterpolatedAsync($"EXEC dbo.PersonAccess_Modify @AccessList={accessList}, @Result={resultParameter} OUTPUT");

            return ((int)resultParameter.Value) == 1 ? true : false;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<IEnumerable<RoleClaimDto>> GetRoleClaims(List<string> roleName, string connectionString)
    {
        SqlConnection conn = null;
        try
        {            

            if (!string.IsNullOrEmpty(connectionString))
            {
                List<RoleClaimDto> roleClaimDtos = new List<RoleClaimDto>();

                conn = new SqlConnection(connectionString);
               

                string query = "SELECT RC.* FROM Roles R JOIN RoleClaims RC on R.Id = RC.RoleId WHERE R.Name in (";
                

                foreach (string s in roleName)
                {
                    query += "'" + s + "',";
                }
                query = query.Remove(query.Length - 1, 1) + ")" ;


                SqlCommand sqlCommand = new SqlCommand(query, conn);
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }

                SqlDataReader adapter = await sqlCommand.ExecuteReaderAsync();

                while (adapter.Read())
                {
                    RoleClaimDto dto = new RoleClaimDto();
                    dto.Id = int.Parse(adapter["Id"].ToString());
                    dto.ClaimType = adapter["ClaimType"].ToString();
                    dto.RoleId = Guid.Parse(adapter["RoleId"].ToString());
                    dto.ClaimValue = adapter["ClaimValue"].ToString();

                    roleClaimDtos.Add(dto);
                }

                return roleClaimDtos;
            }

            return null;
        }
        catch
        { throw; }
        finally
        {
            if(conn != null && conn.State != ConnectionState.Closed)
            {
                conn.Close();
                conn.Dispose();
            }
        }
    }
}
