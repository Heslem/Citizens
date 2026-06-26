using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace Citizens
{
    internal class BanishUtils
    {
        // TODO: this working only for family, it need to be work with friends also

        // TODO: //Find.WorldPawns.PassToWorld(m, RimWorld.Planet.PawnDiscardDecideMode.KeepForever);
        internal static void Banish(Pawn pawn)
        {
            if (Citizens.Instance.Pawns.Contains(pawn))
            {
                Citizens.Instance.Pawns.Remove(pawn);
            }

            foreach (var other in Citizens.Instance.Pawns)
            {
                if (other == null || other.Faction != Faction.OfPlayer)
                    continue;
                int opinion = other.relations.OpinionOf(pawn);
                
                if (opinion > CitizensSettings.opinionThreshold)
                {
                    other.needs.mood.thoughts.memories.TryGainMemory(ThoughtDef.Named("MyFriendWasBanish"));
                }
            }
            PawnBanishUtility.Banish(pawn, false);
        }
    }
}
