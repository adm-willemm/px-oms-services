namespace OMS.WMS.Company.Service.Command.Retailer;

public record DeleteTerminalCommand(Guid RetailerId, Guid TellerId) : IRequest<OMSResponse>;