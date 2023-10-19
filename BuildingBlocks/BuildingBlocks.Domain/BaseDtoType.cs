namespace BuildingBlocks.Domain;

public class BaseDtoType<TDto, TEntity> : BaseORMType<TDto, TEntity>
        where TDto : class, new()
        where TEntity : class, new()
{
    public Guid Id { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset Created { get; set; } = DateTimeOffset.Now;
    public Guid CreatedBy { get; set; }
    public DateTimeOffset? Modified { get; set; } = DateTimeOffset.Now;
    public Guid? ModifiedBy { get; set; }
}
