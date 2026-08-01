namespace ToDoList.Application.DTOs
{
    public class PagedResult<T>
    {
        public int Total {  get; set; }
        public int PageIndex { get; set; }
        public IEnumerable<T> Items { get; set; }
    }
}
