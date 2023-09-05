namespace BuildingBlocks.Infrastructure.ValidationManager.Interface
{
    public interface IValidationServiceFactory
    {
        IValidationService<T> GetValidationService<T>();
    }
}
