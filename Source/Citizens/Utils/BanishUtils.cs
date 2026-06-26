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

            PawnUtils.GiveThoughtBecauseOfDeathOrBanish(pawn, false);
            PawnBanishUtility.Banish(pawn, false);
        }
    }
}
