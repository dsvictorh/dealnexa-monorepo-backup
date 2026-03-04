import { DealProgresses, DealStatuses } from '../enums';

export class Deals {
   public static readonly NonUpdateStatuses: DealStatuses[] = [
      DealStatuses.Discontinued,
      DealStatuses.Archived,
      DealStatuses.Paused
   ];

   public static readonly NonPauseResumeStatuses: DealStatuses[] = [DealStatuses.Discontinued, DealStatuses.Archived];

   public static readonly NonDiscontinueStatuses: DealStatuses[] = [DealStatuses.Archived];

   public static readonly NonArchiveStatuses: DealStatuses[] = [DealStatuses.Active, DealStatuses.Paused];

   public static readonly NonReversibleProgresses: DealProgresses[] = [DealProgresses.LOIExclusivity];
}
