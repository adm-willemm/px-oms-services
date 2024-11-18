using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardSection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.JobCardSection
{
    public class GetJobCardSectionByIdQueryHandler : IRequestHandler<GetJobCardSectionByIdQuery, OMSResponse>
    {
        private readonly IJobCardSectionService _jobCardSectionService;

        public GetJobCardSectionByIdQueryHandler(IJobCardSectionService jobCardSectionService)
        {
            _jobCardSectionService = jobCardSectionService;
        }

        public async Task<OMSResponse> Handle(GetJobCardSectionByIdQuery request, CancellationToken cancellationToken)
        {
            var data = await _jobCardSectionService.GetByIdAsync(request.Id);

            if (data == null)
                return OMSResponse.CustomResponse(false, null, "Job card section was not found");

            return OMSResponse.SuccessResponse(data);
        }
    }
}
