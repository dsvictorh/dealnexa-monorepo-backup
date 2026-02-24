using DataLayer;

namespace BusinessLayer.Results
{
    public class PaginatedResult<T>
    { 
        public required List<T> Items { get; set; }
        public required QueryPage Page { get; set; }
    }
}
