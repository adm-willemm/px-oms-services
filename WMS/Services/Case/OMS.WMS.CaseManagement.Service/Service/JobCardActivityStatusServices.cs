using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Service
{
    public class JobCardActivityStatusServices : IJobCardActivityStatusService
    {
        private readonly OMSWMSDbContext _context;
        public JobCardActivityStatusServices(OMSWMSDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<JobCardActivityStatus>> GetAllActiveAsync()
        {
            return await _context.JobCardActivityStatuses.Where(x => x.IsActive).ToListAsync();
        }

        public async Task<IEnumerable<JobCardActivityStatus>> GetAllAsync()
        {
            return await _context.JobCardActivityStatuses.ToListAsync();
        }

        public async Task<JobCardActivityStatus> GetByIdAsync(int jobId)
        {
            return await _context.JobCardActivityStatuses.FirstOrDefaultAsync(x => x.Id == jobId);
        }
    }
}
