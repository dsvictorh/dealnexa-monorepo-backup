import { LevelColor, Option } from '../interfaces';

export enum DealProgresses {
   None,
   InitialAssesment,
   Level2Assesment,
   LOIExclusivity,
   FinalAgreements,
   Closing,
   PostCloseIntegration,
   ClosedWon
}

export const dealProgressLabels: Record<DealProgresses, string> = {
   [DealProgresses.None]: 'None',
   [DealProgresses.InitialAssesment]: 'Initial Assesment',
   [DealProgresses.Level2Assesment]: 'Level 2 Assesment',
   [DealProgresses.LOIExclusivity]: 'LOI & Exclusivity',
   [DealProgresses.FinalAgreements]: 'Final Agreements',
   [DealProgresses.Closing]: 'Closing',
   [DealProgresses.PostCloseIntegration]: 'Post-Close Integration',
   [DealProgresses.ClosedWon]: 'Closed Won'
};

export const dealProgressOptions: Option<DealProgresses>[] = [
   { label: 'Initial Assessment', value: DealProgresses.InitialAssesment },
   { label: 'Level 2 Assessment', value: DealProgresses.Level2Assesment },
   { label: 'LOI & Exclusivity', value: DealProgresses.LOIExclusivity },
   { label: 'Final Agreements', value: DealProgresses.FinalAgreements },
   { label: 'Closing', value: DealProgresses.Closing },
   { label: 'Post-Close Integration', value: DealProgresses.PostCloseIntegration },
   { label: 'Closed Won', value: DealProgresses.ClosedWon }
];

export const dealProgressColors: Record<DealProgresses, LevelColor> = {
   [DealProgresses.None]: 'neutral',
   [DealProgresses.InitialAssesment]: 'neutral',
   [DealProgresses.Level2Assesment]: 'info',
   [DealProgresses.LOIExclusivity]: 'warning',
   [DealProgresses.FinalAgreements]: 'warning',
   [DealProgresses.Closing]: 'danger',
   [DealProgresses.PostCloseIntegration]: 'success',
   [DealProgresses.ClosedWon]: 'neutral'
};
