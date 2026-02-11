using BusinessLayer;
using Mapster;

namespace WebApi.Extensions
{
    public static class ServiceResponseExtensionMethods
    {
        public static ApiResponse AdaptResponse<TValue, TData>(this ServiceResponse<TValue> source, ApiResponse destination) where TValue : BusinessLayer.Results.IResult
        {
            if (source.Value != null)
            {
                destination.Data = source.Value.Adapt<TData>();
            }

            return source.Adapt(destination, TypeAdapterConfig.GlobalSettings);
        }
    }
}
