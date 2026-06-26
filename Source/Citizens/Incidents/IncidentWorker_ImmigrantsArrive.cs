using Citizens.Utils;
using RimWorld;
using System;
using Verse;

namespace Citizens
{
    internal class IncidentWorker_ImmigrantsArrive : IncidentWorker
    {
        private readonly CitizensGameComponent _citizens;

        protected override bool CanFireNowSub(IncidentParms parms)
        {
            return Citizens.Instance.Pawns.Count < CitizensSettings.maxCitizens || 
                !_citizens.Immigrants.IsContinue() ||
                Find.AnyPlayerHomeMap == null;
        }

        public IncidentWorker_ImmigrantsArrive()
        {
            _citizens = CitizensGameComponent.Instance;
        }

        protected override bool TryExecuteWorker(IncidentParms parms)
        {

            if (SharedUtils.GetAverageMoodOnCurrentMap() < CitizensSettings.moodThreshold)
            {
                if (CitizensSettings.alertUnsuccessfulImmigration)
                    Find.LetterStack.ReceiveLetter(
                    "Citizens_ImmigrantsFearLetter".Translate(),
                    "Citizens_ImmigrantsFearLetterDesc".Translate(),
                    LetterDefOf.NeutralEvent);

                return false;
            }

            if (CitizensSettings.isDependOnMoodAndWealth)
            {
                // TODO: logic
            }
            else
            {
                int count = CitizensSettings.immigrantRange.RandomInRange;
                int time = CitizensSettings.immigrantTimeToArrive.RandomInRange * 24;
                // TODO: debug
                time = 1;

                CitizensGameComponent.Instance.Immigrants.StartImmigration(time, count, parms.spawnCenter);
                
                Find.LetterStack.ReceiveLetter(
                    "Citizens_ImmigrantsLetter".Translate(),
                    "Citizens_ImmigrantsLetterDesc".Translate(count),
                    LetterDefOf.PositiveEvent);

                return true;

            }
            return false;
        }
    }
}
