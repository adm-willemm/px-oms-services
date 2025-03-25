using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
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
    public class UpdateContactDetailHandler : IRequestHandler<UpdateContactDetailQuery, OMSResponse>
    {
        private readonly IPersonService _personService;        
        public UpdateContactDetailHandler(IPersonService personService)
        {
            _personService = personService;            
        }

        public async Task<OMSResponse> Handle(UpdateContactDetailQuery query, CancellationToken cancellationToken)
        {
            var contactDetail = await _personService.GetContactDetailById(query.model.Id);
            if (contactDetail == null)
                return OMSResponse.CustomExistsResponse(query.model, "Could not find a Contact Detail record to update!");

            var validationResult = new CreateContactDetailRequestValidator().Validate(query.model);
            if (!validationResult.IsValid)
                return OMSResponse.BadRequestResponse(validationResult.Errors);

            query.model.Created = contactDetail.Created;
            query.model.CreatedBy = contactDetail.CreatedBy;

            if (await _personService.UpdateContactDetail(query.model.Adapt<BuildingBlocks.Domain.Entities.ContactDetail>()))
                return OMSResponse.SuccessResponse(query.model);

            return OMSResponse.CustomResponse(false);
        }
    }
}
