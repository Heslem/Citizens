using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using Verse.Noise;

namespace Citizens.Utils
{
    internal static class SharedUtils
    {
        private static readonly Dictionary<SkillDef, WorkTypeDef[]> SkillToWorkTypes = new()
{
    { SkillDefOf.Mining,        new[] { DefDatabase<WorkTypeDef>.GetNamed("Mining") } },
    { SkillDefOf.Shooting,      new[] { DefDatabase<WorkTypeDef>.GetNamed("Hunting") } },
    { SkillDefOf.Construction,  new[] { DefDatabase<WorkTypeDef>.GetNamed("Construction") } },
    { SkillDefOf.Cooking,       new[] { DefDatabase<WorkTypeDef>.GetNamed("Cooking") } },
    { SkillDefOf.Plants,        new[] { DefDatabase<WorkTypeDef>.GetNamed("PlantCutting"), DefDatabase<WorkTypeDef>.GetNamed("Growing") } },
    { SkillDefOf.Animals,       new[] { DefDatabase<WorkTypeDef>.GetNamed("Handling") } },
    { SkillDefOf.Medicine,      new[] { DefDatabase<WorkTypeDef>.GetNamed("Doctor") } },
    { SkillDefOf.Artistic,      new[] { DefDatabase<WorkTypeDef>.GetNamed("Art") } },
    { SkillDefOf.Crafting,      new[] { DefDatabase<WorkTypeDef>.GetNamed("Crafting"), DefDatabase<WorkTypeDef>.GetNamed("Smithing"), DefDatabase<WorkTypeDef>.GetNamed("Tailoring") } },
    { SkillDefOf.Social,        new[] { DefDatabase<WorkTypeDef>.GetNamed("Warden") } },
    { SkillDefOf.Intellectual,  new[] { DefDatabase<WorkTypeDef>.GetNamed("Research") } }
};

        

        public static void SetPriorityWorkBySkill(Pawn pawn, SkillDef skill, int priority)
        {
            if (pawn == null || skill == null) return;

            if (SkillToWorkTypes.TryGetValue(skill, out var workTypes))
            {
                foreach (var workType in workTypes)
                {
                    if (!pawn.WorkTypeIsDisabled(workType))
                    {
                        pawn.workSettings.SetPriority(workType, priority);
                    }
                }
            }
            
        }

        public static float GetAverageMood(IEnumerable<Pawn> pawns)
        {
            if (pawns == null)
                return 0f;

            float sum = 0f;
            int count = 0;

            foreach (var pawn in pawns)
            {
                if (pawn?.needs?.mood != null)
                {
                    sum += pawn.needs.mood.CurLevel * 100f;
                    count++;
                }
            }

            return count == 0 ? 0f : sum / count;
        }

        public static float GetAverageMoodOnCurrentMap()
        {
            return GetAverageMood(Find.CurrentMap.mapPawns.FreeColonists);
        }
    }
}
