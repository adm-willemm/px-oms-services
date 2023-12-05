namespace OMS.WMS.Company.Service.Command.Retailer;

public record DeleteTellerCommand(Guid TellerId, Guid RetailerId) : IRequest<OMSResponse>;