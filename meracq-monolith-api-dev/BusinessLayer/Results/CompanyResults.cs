namespace BusinessLayer.Results
{
    public class CompanyResult : Result
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required string Url { get; set; }
    }
}
