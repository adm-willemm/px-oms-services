namespace BuildingBlocks.Domain.Models.Response
{
    public abstract record PageDetails
    {
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public int PageSize { get; set; } = 0;
    }
}
