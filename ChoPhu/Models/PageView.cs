namespace ChoPhu.Models
{
    public class PageView
    {
        public IEnumerable<ViewModel>? viewModels { get; set; }
        public int currentPage { get; set; }
        public int totalPages { get; set; }
    }
}
