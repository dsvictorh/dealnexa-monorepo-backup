namespace BusinessLayer
{
    public class ServiceResult
    {
        public bool Success { get; set; }
        public Dictionary<string, List<string>> Errors { get; set; }

        public ServiceResult()
        {
            this.Success = true;
            this.Errors = new Dictionary<string, List<string>>();
        }
    }

    public class ServiceResult<T> : ServiceResult where T : class
    {
        public T? Data;
    }
}
