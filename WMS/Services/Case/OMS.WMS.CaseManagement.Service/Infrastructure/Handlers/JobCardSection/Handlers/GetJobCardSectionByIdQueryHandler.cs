using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardSection.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.JobCardSection.Handlers
{
    public class GetJobCardSectionByIdQueryHandler : IRequestHandler<GetJobCardSectionByIdQuery, OMSResponse>
    {
        private readonly IJobCardSectionRepository _jobCardSectionRepository;

        public GetJobCardSectionByIdQueryHandler(IJobCardSectionRepository jobCardSectionRepository)
        {
            _jobCardSectionRepository = jobCardSectionRepository;
        }

        public async Task<OMSResponse> Handle(GetJobCardSectionByIdQuery request, CancellationToken cancellationToken)
        {
            var data = await _jobCardSectionRepository.GetByIdAsync(request.Id);

            if (data == null)
                return OMSResponse.CustomResponse(false, null, "Job card section was not found");

            return OMSResponse.SuccessResponse(data);
        }
    }
}
