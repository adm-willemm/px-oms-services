using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.Infrastructure.MappingManager;

public abstract class MapsterBaseDto<TDto, TEntity> : IRegister
where TDto : class, new()
where TEntity : class, new()
{
    public TEntity ToEntity()
    {
        return this.Adapt<TEntity>();
    }
    public TEntity ToEntity(TEntity entity)
    {
        return (this as TDto).Adapt(entity);
    }
    public static TDto FromEntity(TEntity entity)
    {
        return entity.Adapt<TDto>();
    }
    private TypeAdapterConfig Config { get; set; } = null!;
    public virtual void AddCustomMappings() { }
    protected TypeAdapterSetter<TDto, TEntity> SetCustomMappings()
        => Config.ForType<TDto, TEntity>();
    protected TypeAdapterSetter<TEntity, TDto> SetCustomMappingsInverse()
        => Config.ForType<TEntity, TDto>();
    public void Register(TypeAdapterConfig config)
    {
        Config = config;
        AddCustomMappings();
    }
}
