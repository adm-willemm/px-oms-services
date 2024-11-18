using BuildingBlocks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Service
{
    public class JobCardSectionsServices : IJobCardSectionService
    {
        private readonly OMSWMSDbContext _context;

        public JobCardSectionsServices(OMSWMSDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<JobCardActivitySection>> GetAllActiveAsync()
        {
            return await _context.JobCardActivitySections.Include(x => x.JobCardActivityItems).Where(x => x.IsActive).ToListAsync();
        }

        public async Task<IEnumerable<JobCardActivitySection>> GetAllAsync()
        {
            return await _context.JobCardActivitySections.Include(x => x.JobCardActivityItems).ToListAsync();
        }

        public async Task<JobCardActivitySection> GetByIdAsync(int jobId)
        {
            return await _context.JobCardActivitySections.Include(x => x.JobCardActivityItems).FirstOrDefaultAsync(x => x.Id == jobId);
        }
    }
}
