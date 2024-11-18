using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardActivityStatus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.JobCardActivityStatus
{
    public class GetAllJobCardActivityStatusQueryHandler : IRequestHandler<GetAllJobCardActivityStatusQuery, OMSResponse>
    {
        private readonly IJobCardActivityStatusRepository _jobCardActivityStatusRepository;

        public GetAllJobCardActivityStatusQueryHandler(IJobCardActivityStatusRepository jobCardActivityStatusRepository)
        {
            _jobCardActivityStatusRepository = jobCardActivityStatusRepository;
        }
        public async Task<OMSResponse> Handle(GetAllJobCardActivityStatusQuery request, CancellationToken cancellationToken)
        {
            var data = await _jobCardActivityStatusRepository.GetAllActiveAsync();

            return OMSResponse.SuccessResponse(data);
        }
    }
}
