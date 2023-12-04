namespace BuildingBlocks.Domain;

public class BaseDtoType<TDto, TEntity> : BaseORMType<TDto, TEntity>
        where TDto : class, new()
        where TEntity : class, new()
{
    public Guid Id { get; set; }
    public bool IsDeleted { get; set; } = false;
}
