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
    public class AddPersonToCompanyHandler : IRequestHandler<AddPersonToCompanyQuery, OMSResponse>
    {
        private readonly IPersonService _personService;        
        public AddPersonToCompanyHandler(IPersonService personService)
        {
            _personService = personService;            
        }

        public async Task<OMSResponse> Handle(AddPersonToCompanyQuery query, CancellationToken cancellationToken)
        {
            var instance = await _personService.AddPersonToCompanyQuery(query.personId, query.companyId);
            if (instance != null)
                return OMSResponse.SuccessResponse(instance.Adapt<BuildingBlocks.Domain.Models.PersonDto>());

            return OMSResponse.CustomResponse(false);
        }
    }
}
