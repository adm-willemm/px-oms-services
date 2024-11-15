using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Contract
{
    public interface IJobCardSectionRepository
    {
        Task<JobCardActivitySection> GetAllAsync();
        Task<JobCardActivitySection> GetAllActiveAsync();
        Task<JobCardActivitySection> GetByIdAsync(string jobId);
    }
}
