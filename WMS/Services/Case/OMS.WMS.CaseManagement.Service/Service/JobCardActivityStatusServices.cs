using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Service
{
    public class JobCardActivityStatusServices : IJobCardActivityStatusRepository
    {
        private readonly IRepositoryService<JobCardActivityStatus> _jobCardActivityStatus;
        public JobCardActivityStatusServices(IRepositoryService<JobCardActivityStatus> jobCardActivityStatus)
        {
            _jobCardActivityStatus = jobCardActivityStatus;
        }
        public async Task<IEnumerable<JobCardActivityStatus>> GetAllActiveAsync()
        {
            return await _jobCardActivityStatus.GetAsync(x => x.IsActive);
        }

        public async Task<IEnumerable<JobCardActivityStatus>> GetAllAsync()
        {
            return await _jobCardActivityStatus.GetAsync(x => x.SortId > 0);
        }

        public async Task<IEnumerable<JobCardActivityStatus>> GetByIdAsync(int jobId)
        {
            return await _jobCardActivityStatus.GetAsync(x => x.Id == jobId);
        }
    }
}
