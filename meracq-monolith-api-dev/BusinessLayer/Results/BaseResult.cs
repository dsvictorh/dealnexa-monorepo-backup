using DataLayer;

namespace BusinessLayer.Results
{
    public interface IResult { }

    public abstract class Result : IResult { }

    public class ListResult<T> : List<T>, IResult
        where T : Result
    {
    }

    public class PaginatedResult<T> : IResult where T : Result
    { 
        public required List<T> Items { get; set; }
        public required QueryPage Page { get; set; }
    }
}
