
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreatePaymentMethodCommand(BuildingBlocks.Domain.Models.PaymentMethodDto model) : IRequest<OMSResponse> { }