namespace BuildingBlocks.Infrastructure.Validation
{
    public interface IValidationServiceFactory
    {
        IValidationService<T> GetValidationService<T>();
    }
}
