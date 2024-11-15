using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardSection.Queries
{
    public record class GetJobCardSectionByIdQuery(Guid Id) : IRequest<OMSResponse>;
}
