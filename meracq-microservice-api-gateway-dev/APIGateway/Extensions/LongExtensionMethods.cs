namespace ApiGateway.Extensions
{
    public static class LongExtensionMethods
    {
        public static bool IsBetween(this long input, long min, long max)
        { 
            return input >= min && input <= max;
        }
    }
}
