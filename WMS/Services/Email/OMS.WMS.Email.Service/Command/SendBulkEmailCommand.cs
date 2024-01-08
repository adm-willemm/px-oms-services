using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Email.Service.Command
{
    public record SendBulkEmailCommand(OMS.WMS.Email.Data.EmailModel emailModel) : IRequest<OMSResponse>;
}
 