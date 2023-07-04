using OMS.WMS.Retailer.Service.Command;

namespace OMS.WMS.Retailer.Service.Handler;

public class CreateRetailerHandler : IRequestHandler<CreateRetailerCommand, bool>
{
    public CreateRetailerHandler()
    {
            
    }

    public Task<bool> Handle(CreateRetailerCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}