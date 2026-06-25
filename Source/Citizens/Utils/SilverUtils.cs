using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace Citizens
{
    internal static class SilverUtils
    {
        public static bool ColonyHasEnoughSilver(Map map, int silverAmount, out List<Thing> silver)
        {
            int amount = 0;
            List<Thing> silverThings = [];

            List<SlotGroup> allGroupsListForReading = map.haulDestinationManager.AllGroupsListForReading;
            for (int i = 0; i < allGroupsListForReading.Count; i++)
            {
                foreach (Thing outerThing in allGroupsListForReading[i].HeldThings)
                {
                    Thing innerIfMinified = outerThing.GetInnerIfMinified();

                    if (innerIfMinified.def == ThingDefOf.Silver)
                    {
                        amount += innerIfMinified.stackCount;
                        silverThings.Add(innerIfMinified);
                    }
                }
            }
            silver = silverThings;

            return amount > silverAmount;
        }

        public static bool ProcessSilverOnMap(Map map, int silverAmount)
        {

            if (ColonyHasEnoughSilver(map, silverAmount, out List<Thing> silverThings))
            {
                while (silverAmount > 0)
                {
                    for (int i = 0; i < silverThings.Count; i++)
                    {
                        int num = Math.Min(silverAmount, silverThings[i].stackCount);
                        if (num <= 0)
                            break;

                        silverThings[i].SplitOff(num).Destroy(DestroyMode.Vanish);
                        silverAmount -= num;
                    }
                }
                return true;
            }

            return false;
        }
    }
}
