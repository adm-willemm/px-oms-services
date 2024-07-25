
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateBankAccountTypeCommand(BuildingBlocks.Domain.Models.BankAccountTypeDto model) : IRequest<OMSResponse>;