using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Person.Service.Handler
{
    public class CreatePersonHandler : IRequestHandler<CreatePersonQuery, OMSResponse>
    {
        private readonly IPersonService _personService;        
        public CreatePersonHandler(IPersonService personService)
        {
            _personService = personService;            
        }

        public async Task<OMSResponse> Handle(CreatePersonQuery query, CancellationToken cancellationToken)
        {
            var instance = await _personService.GetPersonById(query.model.Id);
            if (instance != null)
                return OMSResponse.RecordExistsConflictResponse(query.model.Adapt<PersonDto>(), "Person record already exists!");

            query.model.Id = Guid.NewGuid();
            instance = await _personService.CreatePerson(query.model.Adapt<BuildingBlocks.Domain.Entities.Person>());
            if (instance != null)
                return OMSResponse.SuccessResponse(instance);

            return OMSResponse.CustomResponse(false);
        }
    }
}
