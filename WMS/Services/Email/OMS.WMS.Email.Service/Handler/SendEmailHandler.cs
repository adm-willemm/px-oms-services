using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Email.Service.Command;
using OMS.WMS.Email.Service.Core.Interfaces;

namespace OMS.WMS.Email.Service.Handler
{
    public class SendEmailHandler : IRequestHandler<SendEmailCommand, OMSResponse>
    {
        private readonly IEmailService _emailService;

        public SendEmailHandler(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public async Task<OMSResponse> Handle(SendEmailCommand request, CancellationToken cancellationToken)
        {
            var response = await _emailService.SendEmail(request.emailModel);

            return OMSResponse.CustomExistsResponse(response);
        }
    }
}
