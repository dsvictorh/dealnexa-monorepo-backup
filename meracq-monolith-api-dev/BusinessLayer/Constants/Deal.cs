using BusinessLayer.Enums;

namespace BusinessLayer.Constants
{
    public static class Deals
    {
        public static readonly int[] NonUpdateStatusses = 
        [
            (int)DealStatuses.Discontinued,
            (int)DealStatuses.Archived,
            (int)DealStatuses.Paused
        ];

        public static readonly int[] NonPauseResumeStatusses = 
        [
            (int)DealStatuses.Discontinued,
            (int)DealStatuses.Archived
        ];

        public static readonly int[] NonDiscontinueStatusses = 
        [
            (int)DealStatuses.Archived
        ];

        public static readonly int[] NonArchiveStatusses = 
        [
            (int)DealStatuses.Active,
            (int)DealStatuses.Paused
        ];

        public static readonly int[] NonReversibleProgresses = 
        [
            (int)DealProgresses.LOIExclusivity
        ];
    }
}
