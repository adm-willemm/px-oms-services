namespace BuildingBlocks.Infrastructure.ValidationManager.Interface
{
    public interface IValidationService<T>
    {
        List<string> Validate(T model);
    }
}
