using RimWorld;
using Verse;

namespace Citizens
{
    internal static class PawnUtils
    {
        public static Pawn GenerateImmigrant()
        {
            PawnGenerationRequest request = new(
                    PawnKindDefOf.Colonist, Faction.OfPlayer,
                    PawnGenerationContext.PlayerStarter, null,
                    false, false, false, true, false, 5,
                    false, true, true, true, true,
                    false, false, false,
                    false, -1, -1, null, 1, null);

            if (ModsConfig.IdeologyActive)
                request.FixedIdeo = Faction.OfPlayer.ideos.PrimaryIdeo;

            if (Find.Storyteller.difficulty.ChildrenAllowed && CitizensSettings.childrenChange != 0
                && Rand.Range(1, 100) <= CitizensSettings.childrenChange)
            {
                request.FixedBiologicalAge = Rand.Range(6, 16);
            }
            
            Pawn pawn = PawnGenerator.GeneratePawn(request);

            Thing thing = ThingMaker.MakeThing(ThingDefOf.Silver);
            thing.stackCount = 20;


            pawn.inventory.TryAddAndUnforbid(thing);


            if (CitizensSettings.debuffImmigrants)
            {
                var skills = pawn.skills.skills;
                int goodSkills = 0;
                for (int j = 0; j < skills.Count; j++)
                {
                    if (skills[j].Level > CitizensSettings.skillThreshold)
                    {
                        skills[j].passion = Passion.Major;
                        SharedUtils.SetPriorityWorkBySkill(pawn, skills[j].def, 1);
                        goodSkills++;
                        continue;
                    }
                    skills[j].Level = 0;
                    skills[j].passion = Passion.None;

                    SharedUtils.SetPriorityWorkBySkill(pawn, skills[j].def, 0);
                }

                // TODO: reroll because of really bad pawn. it not good code
                if (goodSkills == 0)
                {
                    return GenerateImmigrant();
                }
            }

            return pawn;
        }


        public enum BanishOrDeath
        {
            Banish,
            Death
        }

        public static void GiveThoughtBecauseOfDeathOrBanish(in Pawn pawn, bool isDeath)
        {
            foreach (var other in Citizens.Instance.Pawns)
            {
                if (other == null || other.Faction != Faction.OfPlayer)
                    continue;
                int opinion = other.relations.OpinionOf(pawn);

                if (opinion > CitizensSettings.opinionThreshold)
                {
                    if (isDeath)
                        other.needs.mood.thoughts.memories.TryGainMemory(ThoughtDef.Named("MyFriendDied"));
                    else
                        other.needs.mood.thoughts.memories.TryGainMemory(ThoughtDef.Named("MyFriendWasBanish"));
                }
            }
        }
    }
}
