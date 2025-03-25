using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardSection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.JobCardSection
{
    public class GetAllJobCardSectionsQueryHandler : IRequestHandler<GetAllJobCardSectionsQuery, OMSResponse>
    {
        private readonly IJobCardSectionService _jobCardSectionService;

        public GetAllJobCardSectionsQueryHandler(IJobCardSectionService jobCardSectionService)
        {
            _jobCardSectionService = jobCardSectionService;
        }

        public async Task<OMSResponse> Handle(GetAllJobCardSectionsQuery request, CancellationToken cancellationToken)
        {
            var data = await _jobCardSectionService.GetAllAsync();

            return OMSResponse.SuccessResponse(data);
        }
    }
}
