namespace BuildingBlocks.Domain.Models.Response
{
    public abstract record BaseOutputModel
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public DateTimeOffset Created { get; set; } 
    }
}
