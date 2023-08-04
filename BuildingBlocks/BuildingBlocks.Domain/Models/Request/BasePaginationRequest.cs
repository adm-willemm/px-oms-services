using BuildingBlocks.Domain.Enums;

namespace BuildingBlocks.Domain.Models.Request
{
    public abstract record BasePaginationRequest
    { 
        const int maxPageSize = 50;
        public int PageNumber { get; set; } = 1;

        private int _pageSize = 10;
        public int PageSize
        {
            get { return _pageSize; }
            set { _pageSize = (value > maxPageSize) ? maxPageSize : value; }
        }
        public virtual SortByEnum SortBy { get; set; } = SortByEnum.MostRecent;
    }
}
