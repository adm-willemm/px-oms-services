using OMS.WMS.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Service
{
    public class JobCardSections : IJobCardSectionRepository
    {
        private readonly OMSWMSDbContext _context;

        public JobCardSections(OMSWMSDbContext oMSWMSDbContext)
        {
            _context = oMSWMSDbContext;
        }
        public async Task<JobCardActivitySection> GetAllActiveAsync()
        {
            return await _context.Firs
        }

        public async Task<JobCardActivitySection> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<JobCardActivitySection> GetByIdAsync(string jobId)
        {
            throw new NotImplementedException();
        }
    }
}
