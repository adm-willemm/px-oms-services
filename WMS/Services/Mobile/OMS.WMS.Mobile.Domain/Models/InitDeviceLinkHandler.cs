using MediatR;

namespace OMS.WMS.Mobile.Domain.Models;

public class InitDeviceLinkHandler : IRequestHandler<InitDeviceLinkCommand, Guid>
{
    public Task<Guid> Handle(InitDeviceLinkCommand request, CancellationToken cancellationToken)
    {
        /// todo: 
        ///     1. validate pid exists as a person
        ///     2. create person-device mapping record, using associated company-id & a new warehouse record
        throw new NotImplementedException();
    }
}
