
using Mapster;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetPersonsHandler : IRequestHandler<GetPersonsQuery, OMSResponse>
{
    private readonly Services.IPersonAccessService _personAccessService;

    public GetPersonsHandler(Services.IPersonAccessService personAccessSvc)
    {
        _personAccessService = personAccessSvc;
    }

    public async Task<OMSResponse> Handle(GetPersonsQuery query, CancellationToken token)
    {
        //  todo:   these should be set from the ui, temporary filter to only use persons from the ithuba/zamani/paytronix companies!
        query.request.Filter.CompanyId = new string[] {
            "1CC5443E-F36B-1410-86C6-009F302A92A7" ,
            "4BCD443E-F36B-1410-86C6-009F302A92A7" ,
            "12E3443E-F36B-1410-86C6-009F302A92A7" ,
            "17E3443E-F36B-1410-86C6-009F302A92A7" ,
            "4DE4443E-F36B-1410-86C6-009F302A92A7" ,
            "52E4443E-F36B-1410-86C6-009F302A92A7" ,
            "A1EF443E-F36B-1410-86C6-009F302A92A7" ,
            "111B453E-F36B-1410-86C6-009F302A92A7" ,
            "BC2A453E-F36B-1410-86C6-009F302A92A7" ,
            "BE34453E-F36B-1410-86C6-009F302A92A7" ,
            "C034453E-F36B-1410-86C6-009F302A92A7" ,
            "0439453E-F36B-1410-86C6-009F302A92A7" ,
            "3C45453E-F36B-1410-86C6-009F302A92A7" ,
            "AA4C453E-F36B-1410-86C6-009F302A92A7" ,
            "144D453E-F36B-1410-86C6-009F302A92A7" ,
            "D44F453E-F36B-1410-86C6-009F302A92A7" ,
            "A065453E-F36B-1410-86C6-009F302A92A7" ,
            "DC7A453E-F36B-1410-86C6-009F302A92A7" ,
            "187F453E-F36B-1410-86C6-009F302A92A7" ,
            "2667453E-F36B-1410-86C6-009F302A92A7"
        }.Select(e => Guid.Parse(e)).ToArray();

        var response = await _personAccessService.GetPersons(query.request, token);
        var data = response.EntityData?.Adapt<List<BuildingBlocks.Domain.Models.PersonDto>>();

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Persons = data,
                        CurrentPage = query.request.Pagination.Page,
                        PageSize = query.request.Pagination.PageSize,
                        OrderBy = query.request.Pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(response.TotalCount / (double)query.request.Pagination.PageSize)
                    });
    }
}
