using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.Person.Service.Handler;

public class DeletePersonHandler : IRequestHandler<DeletePersonQuery, OMSResponse>
{
    private readonly IPersonService _personService;
    public DeletePersonHandler(IPersonService personService)
    {
        _personService = personService; 
    }

    public async Task<OMSResponse> Handle(DeletePersonQuery query, CancellationToken cancellationToken)
    {
        var instance = await _personService.GetPersonById(query.personId);
        
        if (instance.IsNull())
            return OMSResponse.CustomExistsResponse(query, "Could not find a Person record to delete!");


        instance.IsDeleted = true;
        var result = await _personService.UpdatePerson(instance);

        return OMSResponse.CustomResponse(result);
    }
}
