namespace BuildingBlocks.Domain.Models.Request;

public class BaseApiRequest<T>
{
    public T? Data { get; set; }

    public static BaseApiRequest<T> Create(T data)
    {
        return new BaseApiRequest<T>
        {
            Data = data
        };
    }
}

