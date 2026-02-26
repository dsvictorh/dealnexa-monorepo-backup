using BusinessLayer.Enums;

namespace BusinessLayer.Constants
{
    public static class Deals
    {
        public static readonly int[] NonUpdateStatusses = 
        [
            (int)DealStatusses.Discontinued,
            (int)DealStatusses.Archived
        ];
    }
}
