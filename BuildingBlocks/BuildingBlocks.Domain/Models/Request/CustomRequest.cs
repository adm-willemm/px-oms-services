namespace BuildingBlocks.Domain.Models.Request;

public class CustomRequest<T> : BaseApiRequest<T>
{
    public string? RequestId { get; set; }
    public string? ClientId { get; set; }

    public static CustomRequest<T> FromBaseRequest(BaseApiRequest<T> baseRequest, string requestId, string clientId)
    {
        return new CustomRequest<T>
        {
            Data = baseRequest.Data,
            RequestId = requestId,
            ClientId = clientId
        };
    }
}
