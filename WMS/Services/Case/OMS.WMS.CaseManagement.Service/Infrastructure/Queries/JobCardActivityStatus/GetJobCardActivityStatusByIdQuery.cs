using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardActivityStatus
{
    public record class GetJobCardActivityStatusByIdQuery(int Id) : IRequest<OMSResponse>;
}
