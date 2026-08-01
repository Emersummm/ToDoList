namespace ToDoList.Application.DTOs
{
    public class PagedResult<T>
    {
        public int Total {  get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public IEnumerable<T> Items { get; set; }

        public PagedResult<TDestination> Map<TDestination>(Func<T, TDestination> mapper)
        {
            return new PagedResult<TDestination>
            {
                Total = Total,
                PageIndex = PageIndex,
                PageSize = PageSize,
                Items = Items.Select(mapper)
            };
        }
    }
}
