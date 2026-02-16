namespace WebApi.DataTransferObjects
{
    public class GetQueryPageDto
    {
        public long Count { get; set; }
        public long Pages { get; set; }
        public int Current { get; set; }
        public int Size { get; set; }
    }

    public class GetPaginatedDto<T>
    {
        public List<T> Items { get; set; } = null!;
        public GetQueryPageDto Page { get; set; } = null!;
    }

    public class ListPaginatedDto
    {
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
    }
}
