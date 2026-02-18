namespace WebApi.DataTransferObjects
{
    public class GetCompanyDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Url { get; set; } = null!;
    }

    public class FilterCompanyDto : ListPaginatedDto
    { 
        public string? Search {  get; set; }    
    }

    public class InsertUpdateCompanyDto
    {
        public string Name { get; set; } = null!;
        public string Url { get; set; } = null!;
    }
}
