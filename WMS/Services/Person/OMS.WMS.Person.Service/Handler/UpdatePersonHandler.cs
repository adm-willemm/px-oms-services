using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OMS.WMS.Person.Data.Validators.Company;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Person.Service.Handler
{
    public class UpdatePersonHandler : IRequestHandler<UpdatePersonQuery, OMSResponse>
    {
        private readonly IPersonService _personService;        
        public UpdatePersonHandler(IPersonService personService)
        {
            _personService = personService;            
        }

        public async Task<OMSResponse> Handle(UpdatePersonQuery query, CancellationToken cancellationToken)
        {
            var person = await _personService.GetPersonById(query.model.Id);
            if (person == null)
                return OMSResponse.CustomExistsResponse(query.model, "Could not find a Person record to update!");

            var validationResult = new CreatePersonRequestValidator().Validate(query.model);
            if (!validationResult.IsValid)
                return OMSResponse.BadRequestResponse(validationResult.Errors);

            query.model.CreatedBy = person.CreatedBy;
            query.model.Created = person.Created;

            if (query.model.ids_usr_sub == null)
                query.model.ids_usr_sub = person.ids_usr_sub;


            var updatedPerson = query.model.Adapt<BuildingBlocks.Domain.Entities.Person>();
            if (updatedPerson.mig_pers_id == null)
                updatedPerson.mig_pers_id = person.mig_pers_id;

            if (await _personService.UpdatePerson(updatedPerson))
                return OMSResponse.SuccessResponse(query.model);

            return OMSResponse.CustomResponse(false);
        }
    }
}
