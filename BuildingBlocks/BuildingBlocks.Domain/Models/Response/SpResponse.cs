using BuildingBlocks.Domain.Constants;

namespace BuildingBlocks.Domain.Models.Response;

public record SpResponse 
{ 
    public bool Success { get; set; }
    public int Code { get; set; } = ApiStatusConstants.BadRequest;
    public string Message { get; set; } = "unable to process request";
    public object? Data { get; set; }

}


