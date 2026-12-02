namespace SportsStore.API.DTOS
{
    public class Pagination<T>
    {
        private int _pageIndex = 1;
        public int PageIndex { get => _pageIndex; set => _pageIndex = value < 1 ? 1 : value; }
        private int _pageSize = 6;
        public int PageSize { get => _pageSize; set => _pageSize = value < 1 ? 1 : value; }
        public int Count { get; set; }
        public IReadOnlyList<T> Data { get; set; }
    }
}
