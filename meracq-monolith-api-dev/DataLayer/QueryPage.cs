namespace DataLayer
{
    public class QueryPage
    {
        public required long Count { get; set; }
        public required long Pages { get; set; }
        public required int Current { get; set; }
        public required int Size { get; set; }
    }
}
