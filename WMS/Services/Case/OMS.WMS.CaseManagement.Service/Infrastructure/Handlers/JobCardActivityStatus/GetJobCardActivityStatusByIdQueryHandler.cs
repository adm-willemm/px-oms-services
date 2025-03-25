using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardActivityStatus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.JobCardActivityStatus
{
    public class GetJobCardActivityStatusByIdQueryHandler : IRequestHandler<GetJobCardActivityStatusByIdQuery, OMSResponse>
    {
        private readonly IJobCardActivityStatusService _jobCardActivityStatusService;

        public GetJobCardActivityStatusByIdQueryHandler(IJobCardActivityStatusService jobCardActivityStatusService)
        {
            _jobCardActivityStatusService = jobCardActivityStatusService;
        }
        public async Task<OMSResponse> Handle(GetJobCardActivityStatusByIdQuery request, CancellationToken cancellationToken)
        {
            var data = await _jobCardActivityStatusService.GetByIdAsync(request.Id);

            if (data == null)
                return OMSResponse.CustomResponse(false, null, "Job card activity status cannot be found.");

            return OMSResponse.SuccessResponse(data);  
        }
    }
}
