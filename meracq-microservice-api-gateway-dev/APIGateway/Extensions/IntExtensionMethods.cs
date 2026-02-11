namespace ApiGateway.Extensions
{
    public static class IntExtensionMethods
    {
        public static bool IsBetween(this int input, int min, int max)
        { 
            return input >= min && input <= max;
        }
    }
}
