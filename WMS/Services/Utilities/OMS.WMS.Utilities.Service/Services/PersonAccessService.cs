
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Expressions;
using System.Xml;
using System.Xml.Serialization;

namespace OMS.WMS.Utilities.Service.Services;

using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Request;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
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

                    if (!string.IsNullOrWhiteSpace(request.Filter.TryMatch))
                    {
                        var tryMatchLower = request.Filter.TryMatch.ToLower().Trim();
                        query = query.Where(e =>
                                                e.Code.ToLower().Contains(tryMatchLower) ||
                                                e.CompanyName.ToLower().Contains(tryMatchLower) ||
                                                (e.RetailerProfile != null && e.RetailerProfile.RetailerId == tryMatchLower));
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

                    if (!string.IsNullOrWhiteSpace(request.Filter.TryMatch))
                    {
                        var tryMatchLower = request.Filter.TryMatch.ToLower().Trim();
                        query = query.Where(e =>
                                                e.Code.ToLower().Contains(tryMatchLower) ||
                                                e.Description.ToLower().Contains(tryMatchLower));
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
        var accessListXml = SerializeToXml(request).ToString();
        var resultParameter = new SqlParameter("@Result", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output,
            Value = 0
        };

        try
        {
            await _context.Database.ExecuteSqlInterpolatedAsync($"EXEC dbo.PersonAccess_Modify @AccessList={accessListXml}, @Result={resultParameter} OUTPUT");

            return ((int)resultParameter.Value) == 1 ? true : false;
        }
        catch (Exception ex)
        {
            throw;
        }
    }
    public static string SerializeToXml(Models.PersonAccessModifyRequest request)
    {
        using (StringWriter writer = new StringWriter())
        {
            using (XmlWriter xmlWriter = XmlWriter.Create(writer))
            {
                new XmlSerializer(typeof(Models.PersonAccessModifyRequest)).Serialize(xmlWriter, request);
                return writer.ToString();
            }
        }
    }
}
