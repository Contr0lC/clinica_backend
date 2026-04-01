namespace Infrastructure.Common.Requests
{
    public class PagedRequest
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class PagedRequest<TFilter> : PagedRequest
    {
        public TFilter? Filter { get; set; }
    }
}
