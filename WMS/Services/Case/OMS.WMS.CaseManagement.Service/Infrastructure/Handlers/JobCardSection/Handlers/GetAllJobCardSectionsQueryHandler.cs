using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardSection.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.JobCardSection.Handlers
{
    public class GetAllJobCardSectionsQueryHandler : IRequestHandler<GetAllJobCardSectionsQuery, OMSResponse>
    {
        private readonly IJobCardSectionRepository _jobCardSectionRepository;

        public GetAllJobCardSectionsQueryHandler(IJobCardSectionRepository jobCardSectionRepository)
        {
            _jobCardSectionRepository = jobCardSectionRepository;
        }

        public async Task<OMSResponse> Handle(GetAllJobCardSectionsQuery request, CancellationToken cancellationToken)
        {
            var data = await _jobCardSectionRepository.GetAllAsync();

            return OMSResponse.SuccessResponse(data);
        }
    }
}
