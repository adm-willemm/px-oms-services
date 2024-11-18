using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardActivityStatus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.JobCardActivityStatus
{
    public class GetAllActiveJobCardActivityStatusQueryHandler : IRequestHandler<GetAllActiveJobCardActivityStatusQuery, OMSResponse>
    {
        private readonly IJobCardActivityStatusService _jobCardActivityStatusService;

        public GetAllActiveJobCardActivityStatusQueryHandler(IJobCardActivityStatusService jobCardActivityStatusService)
        {
            _jobCardActivityStatusService = jobCardActivityStatusService;
        }
        public async Task<OMSResponse> Handle(GetAllActiveJobCardActivityStatusQuery request, CancellationToken cancellationToken)
        {
            var data = await _jobCardActivityStatusService.GetAllAsync();
            
            return OMSResponse.SuccessResponse(data);
        }
    }
}
