using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardSection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.JobCardSection
{
    public class GetAllActiveJobCardSectionsQueryHandler : IRequestHandler<GetAllActiveJobCardSectionsQuery, OMSResponse>
    {
        private readonly IJobCardSectionService _jobCardSectionService;

        public GetAllActiveJobCardSectionsQueryHandler(IJobCardSectionService jobCardSectionService)
        {
            _jobCardSectionService = jobCardSectionService;
        }
        public async Task<OMSResponse> Handle(GetAllActiveJobCardSectionsQuery request, CancellationToken cancellationToken)
        {
            var data = await _jobCardSectionService.GetAllActiveAsync();
            return OMSResponse.SuccessResponse(data);
        }
    }
}
