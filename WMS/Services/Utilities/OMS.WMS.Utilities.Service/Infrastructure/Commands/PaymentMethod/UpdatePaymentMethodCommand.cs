
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdatePaymentMethodCommand(BuildingBlocks.Domain.Models.PaymentMethodDto model) : IRequest<OMSResponse>;