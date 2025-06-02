using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.Person.Service.Handlers;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Person.Service.Commands;
using OMS.WMS.Person.Service.Core.Interfaces;

public class SoftDeletePersonHandler : IRequestHandler<SoftDeletePersonCommand, OMSResponse>
{
    private readonly IPersonService _personService;
    public SoftDeletePersonHandler(IPersonService personService)
    {
        _personService = personService;
    }

    public async Task<OMSResponse> Handle(SoftDeletePersonCommand request, CancellationToken cancellationToken)
    {
        if (!await _personService.SoftDeletePerson(request.personId, request.modifiedById))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(true);
    }
}