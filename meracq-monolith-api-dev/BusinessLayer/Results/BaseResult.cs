namespace BusinessLayer.Results
{
    public interface IResult { }

    public abstract class Result : IResult { }

    public class ListResult<T> : List<T>, IResult
        where T : Result
    {
    }
}
