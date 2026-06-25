using Citizens.Windows;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using Verse.Sound;

namespace Citizens
{
    public class MainButtonWorker_Citizens : MainButtonWorker
    {
        public MainButtonWorker_Citizens()
        {

        }

        public override void Activate()
        {
            if (SilverUtils.ProcessSilverOnMap(Find.CurrentMap, 30))
            {
                ThingDefOf.Silver.soundInteract?.PlayOneShot(new TargetInfo(Find.CameraDriver.MapPosition, Find.CurrentMap));
            }
            
            Find.WindowStack.Add(new CitizensWindow());
        }
    }
}

