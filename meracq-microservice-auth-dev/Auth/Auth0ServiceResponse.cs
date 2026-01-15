using Auth0.Core.Exceptions;

namespace Auth
{
    public class Auth0ServiceResponse<T> : Auth0ServiceResponse
    {
        public T? Data { get; set; }
    }

    public class Auth0ServiceResponse
    {
        public ErrorApiException? Exception { get; set; }
    }
}
