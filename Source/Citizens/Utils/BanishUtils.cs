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
            foreach (var other in pawn.relations.PotentiallyRelatedPawns)
            {
                if (other == null || other.Faction != Faction.OfPlayer)
                    continue;
                int opinion = other.relations.OpinionOf(pawn);
                
                // TODO: setting
                if (opinion > 20)
                {
                    other.needs.mood.thoughts.memories.TryGainMemory(ThoughtDef.Named("MyFriendWasBanish"));
                }
            }
            PawnBanishUtility.Banish(pawn, false);

            if (CitizensGameComponent.Instance.Citizens.Contains(pawn))
            {

                CitizensGameComponent.Instance.Citizens.Remove(pawn);
            }
        }
    }
}
