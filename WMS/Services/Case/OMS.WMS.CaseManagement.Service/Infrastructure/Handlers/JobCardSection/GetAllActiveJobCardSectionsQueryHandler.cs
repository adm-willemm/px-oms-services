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
        private readonly IJobCardSectionRepository _jobCardSectionRepository;

        public GetAllActiveJobCardSectionsQueryHandler(IJobCardSectionRepository jobCardSectionRepository)
        {
            _jobCardSectionRepository = jobCardSectionRepository;
        }
        public async Task<OMSResponse> Handle(GetAllActiveJobCardSectionsQuery request, CancellationToken cancellationToken)
        {
            var data = await _jobCardSectionRepository.GetAllActiveAsync();
            return OMSResponse.SuccessResponse(data);
        }
    }
}
