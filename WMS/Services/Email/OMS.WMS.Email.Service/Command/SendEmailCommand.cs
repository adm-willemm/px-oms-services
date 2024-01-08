using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Email.Service.Command
{
    public record SendEmailCommand(OMS.WMS.Email.Data.SingleEmailModel emailModel) : IRequest<OMSResponse>;
}
 