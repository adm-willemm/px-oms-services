using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Contract
{
    public interface IJobCardActivityStatusRepository
    {
        Task<IEnumerable<JobCardActivityStatus>> GetAllAsync();
        Task<IEnumerable<JobCardActivityStatus>> GetAllActiveAsync();
        Task<IEnumerable<JobCardActivityStatus>> GetByIdAsync(int jobId);
    }
}
