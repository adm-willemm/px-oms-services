using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Email.Service.Command;
using OMS.WMS.Email.Service.Core.Interfaces;

namespace OMS.WMS.Email.Service.Handler
{
    public class SendBulkEmailHandler : IRequestHandler<SendBulkEmailCommand, OMSResponse>
    {
        private readonly IEmailService _emailService;

        public SendBulkEmailHandler(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public async Task<OMSResponse> Handle(SendBulkEmailCommand request, CancellationToken cancellationToken)
        {
            var response = await _emailService.SendBulkEmail(request.emailModel);

            return OMSResponse.CustomExistsResponse(response);
        }
    }
}
