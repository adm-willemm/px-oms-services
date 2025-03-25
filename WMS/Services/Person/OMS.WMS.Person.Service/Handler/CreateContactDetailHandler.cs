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
    public class CreateContactDetailHandler : IRequestHandler<CreateContactDetailQuery, OMSResponse>
    {
        private readonly IPersonService _personService;        
        public CreateContactDetailHandler(IPersonService personService)
        {
            _personService = personService;            
        }

        public async Task<OMSResponse> Handle(CreateContactDetailQuery query, CancellationToken cancellationToken)
        {
            var instance = await _personService.GetContactDetailById(query.model.Id);
            if (instance != null)
                return OMSResponse.RecordExistsConflictResponse(query.model.Adapt<ContactDetailDto>(), "Contact record already exists!");

            query.model.Id = Guid.NewGuid();
            instance = await _personService.CreateContactDetail(query.model.Adapt<BuildingBlocks.Domain.Entities.ContactDetail>());
            if (instance != null)
                return OMSResponse.SuccessResponse(instance);

            return OMSResponse.CustomResponse(false);
        }
    }
}
