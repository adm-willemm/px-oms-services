using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Contract
{
    public interface IJobCardSectionRepository
    {
        Task<IEnumerable<JobCardActivitySection>> GetAllAsync();
        Task<IEnumerable<JobCardActivitySection>> GetAllActiveAsync();
        Task<IEnumerable<JobCardActivitySection>> GetByIdAsync(int jobId);
    }
}
