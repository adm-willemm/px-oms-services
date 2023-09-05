namespace BuildingBlocks.Infrastructure.ValidationManager
{
    public interface IValidationServiceFactory
    {
        IValidationService<T> GetValidationService<T>();
    }
}
