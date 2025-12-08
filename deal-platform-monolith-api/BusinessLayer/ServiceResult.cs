namespace BusinessLayer
{
    public class ServiceResult
    {
        public bool Success { get; set; }
        public List<string> Errors { get; set; }

        public ServiceResult()
        {
            this.Success = true;
            this.Errors = new List<string>();
        }
    }

    public class ServiceResult<T> : ServiceResult where T : class
    {
        public T? Data;
    }
}
