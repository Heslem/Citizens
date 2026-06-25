using RimWorld;
using RimWorld.Planet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace Citizens
{
    internal static class DialogUtils
    {
        public static string GetBanishPawnDialogText(Pawn banishedPawn)
        {
            var sb = new StringBuilder();

            // Основной текст диалога
            sb.Append("ConfirmBanishPawnDialog".Translate(banishedPawn.Label, banishedPawn).Resolve());

            // Списки вещей, которые заберёт с собой
            var equipment = banishedPawn.equipment?.AllEquipmentListForReading;
            var apparel = banishedPawn.apparel?.WornApparel;
            var inventory = (banishedPawn.inventory != null && !banishedPawn.IsCaravanMember())
                            ? banishedPawn.inventory.innerContainer : null;

            bool hasItems = (equipment != null && equipment.Any()) ||
                            (apparel != null && apparel.Any()) ||
                            (inventory != null && inventory.Any());

            if (hasItems)
            {
                sb.AppendLine().AppendLine()
                  .Append("ConfirmBanishPawnDialog_Items".Translate(banishedPawn.LabelShort, banishedPawn).Resolve()
                          .CapitalizeFirst().AdjustedFor(banishedPawn, "PAWN", true))
                  .AppendLine();

                if (equipment != null)
                    foreach (var item in equipment)
                        sb.AppendLine().Append("  - " + item.LabelCap);

                if (apparel != null)
                    foreach (var item in apparel)
                        sb.AppendLine().Append("  - " + item.LabelCap);

                if (inventory != null)
                    foreach (var item in inventory)
                        sb.AppendLine().Append("  - " + item.LabelCap);
            }

            return sb.ToString();
        }
    }
}
