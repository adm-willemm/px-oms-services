using OMS.WMS.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Service
{
    public class JobCardSectionsServices : IJobCardSectionRepository
    {
        private readonly IRepositoryService<JobCardActivitySection> _jobCardActivitySection;

        public JobCardSectionsServices(IRepositoryService<JobCardActivitySection> jobCardActivitySection)
        {
            _jobCardActivitySection = jobCardActivitySection;
        }
        public async Task<IEnumerable<JobCardActivitySection>> GetAllActiveAsync()
        {
            var data = await _jobCardActivitySection.GetAsync(x => x.IsActive);
            return data;
        }

        public async Task<IEnumerable<JobCardActivitySection>> GetAllAsync()
        {
            var data = await _jobCardActivitySection.GetAsync(x => x.SortId > 0);
            return data;
        }

        public async Task<IEnumerable<JobCardActivitySection>> GetByIdAsync(int jobId)
        {
            var data = await _jobCardActivitySection.GetAsync(x => x.Id == jobId);
            return data;
        }
    }
}
