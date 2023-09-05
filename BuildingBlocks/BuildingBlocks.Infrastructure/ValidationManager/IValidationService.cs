namespace BuildingBlocks.Infrastructure.ValidationManager
{
    public interface IValidationService<T>
    {
        List<string> Validate(T model);
    }
}
