using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace Citizens
{
    internal class Alert_ImmigrantsComing : Alert
    {
        private readonly CitizensGameComponent _citizens;

        public Alert_ImmigrantsComing()
        {
            defaultExplanation = "Citizens_ImmigrantsComing".Translate();
            defaultPriority = AlertPriority.High;
            _citizens = CitizensGameComponent.Instance;
        }

        public override AlertReport GetReport()
        {
            if (_citizens.Immigrants.IsContinue())
            {
                defaultLabel = "Citizens_ImmigrantsComingLabel".Translate(_citizens.Immigrants.GetRemained().ToStringTicksToPeriodVerbose());
                return true;
            }

            return false;
        }
    }
}
