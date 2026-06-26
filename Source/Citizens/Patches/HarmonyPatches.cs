using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using Verse;

namespace Citizens
{
    [StaticConstructorOnStartup]
    internal class HarmonyPatches
    {
        static HarmonyPatches()
        {
            new Harmony("rimworld.Citizens").PatchAll(Assembly.GetExecutingAssembly());
        }

        private static readonly Texture2D AutoConvertIcon = ContentFinder<Texture2D>.Get("UI/Banish");

        [HarmonyPatch(typeof(Pawn), nameof(Pawn.GetGizmos))]
        public static class Patch_Pawn_GetGizmos
        {


            public static IEnumerable<Gizmo> Postfix(IEnumerable<Gizmo> __result, Pawn __instance)
            {
                foreach (var gizmo in __result)
                    yield return gizmo;

                if (!__instance.IsColonistPlayerControlled || 
                    !Citizens.Instance.Pawns.Contains(__instance) ||
                    !CitizensSettings.allowBanish
                    ) yield break;

                yield return new Command_Action
                {
                    defaultLabel = "Citizens_BanishLabel".Translate(),
                    defaultDesc = "Citizens_BanishDesc".Translate(),
                    icon = AutoConvertIcon,
                    action = () =>
                    {

                        

                        Dialog_MessageBox window = Dialog_MessageBox.CreateConfirmation(DialogUtils.GetBanishPawnDialogText(__instance), delegate ()
                        {
                            BanishUtils.Banish(__instance);
                        }, true, null, WindowLayer.GameUI);
                        window.forcePause = false;
                        window.draggable = true;
                        window.focusWhenOpened = false;
                        window.resizeable = true;
                        window.onlyDrawInDevMode = true;
                        
                        Find.WindowStack.Add(window);
                    }
                };
            }
        }

       // TODO: other name for citizens
       [HarmonyPatch(typeof(PawnNameColorUtility), nameof(PawnNameColorUtility.PawnNameColorOf))]
        public static class Patch_PawnNameColorUtility_PawnNameColorOf
        {
            public static bool Prefix(ref Color __result, ref Pawn pawn)
            {
                if (CitizensSettings.isJustMigrants && 
                    Citizens.Instance.Pawns.Contains(pawn))
                {
                    __result = Color.red;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(Pawn), "DropBeforeDying")]
        public static class Patch_Pawn_DropBeforeDying
        {
            public static bool Prefix(ref DamageInfo? dinfo, ref Map map, ref bool spawned, Pawn __instance)
            {
                if (CitizensSettings.isJustMigrants && 
                    Citizens.Instance.Pawns.Contains(__instance))
                {
                    PawnUtils.GiveThoughtBecauseOfDeathOrBanish(__instance, true);

                    if (__instance.ParentHolder is Pawn_CarryTracker pawn_CarryTracker && __instance.holdingOwner.TryDrop(__instance, pawn_CarryTracker.pawn.Position, pawn_CarryTracker.pawn.Map, ThingPlaceMode.Near, out Thing thing, null, null, true))
                    {
                        map = pawn_CarryTracker.pawn.Map;
                        spawned = true;
                    }
                    PawnDiedOrDownedThoughtsUtility.RemoveLostThoughts(__instance);
                    PawnDiedOrDownedThoughtsUtility.RemoveResuedRelativeThought(__instance);
                }

                // TODO: nobody cares about original pawns because it like goverment. Joke. Sometimes people love goverment, need the loyalty system
                return false;
            }
        }

        //RimWorld.WorkGiver_DoBill
        //public override Job JobOnThing(Pawn pawn, Thing thing, bool forced = false)
        [HarmonyPatch(typeof(WorkGiver_DoBill))]
        [HarmonyPatch("JobOnThing")]
        class Patch_WorkGiver_DoBill_JobOnThing
        {
            static bool Prefix(Pawn pawn, Thing thing, bool forced)
            {
                return AssignedWorkbenchesComp.AllowedToWorkBench(pawn, thing);
            }
        }

        //RimWorld.WorkGiver_CreateXenogerm
        //public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        [HarmonyPatch(typeof(WorkGiver_CreateXenogerm))]
        [HarmonyPatch("JobOnThing")]
        class Patch_WorkGiver_CreateXenogerm_JobOnThing
        {
            static bool Prefix(Pawn pawn, Thing t, bool forced)
            {
                return AssignedWorkbenchesComp.AllowedToWorkBench(pawn, t);
            }
        }

        //RimWorld.WorkGiver_CreateXenogerm
        //public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        [HarmonyPatch(typeof(WorkGiver_CreateXenogerm))]
        [HarmonyPatch("HasJobOnThing")]
        class Patch_WorkGiver_CreateXenogerm_HasJobOnThing
        {
            static bool Prefix(Pawn pawn, Thing t, bool forced)
            {
                return AssignedWorkbenchesComp.AllowedToWorkBench(pawn, t);
            }
        }

        //RimWorld.WorkGiver_OperateScanner
        //public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        [HarmonyPatch(typeof(WorkGiver_OperateScanner))]
        [HarmonyPatch("JobOnThing")]
        class Patch_WorkGiver_OperateScanner_JobOnThing
        {
            static bool Prefix(Pawn pawn, Thing t, bool forced)
            {
                return AssignedWorkbenchesComp.AllowedToWorkBench(pawn, t);
            }
        }

        //RimWorld.WorkGiver_OperateScanner
        //public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        [HarmonyPatch(typeof(WorkGiver_OperateScanner))]
        [HarmonyPatch("HasJobOnThing")]
        class Patch_WorkGiver_OperateScanner_HasJobOnThing
        {
            static bool Prefix(Pawn pawn, Thing t, bool forced)
            {
                return AssignedWorkbenchesComp.AllowedToWorkBench(pawn, t);
            }
        }

        //RimWorld.WorkGiver_Researcher
        //public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        [HarmonyPatch(typeof(WorkGiver_Researcher))]
        [HarmonyPatch("JobOnThing")]
        class Patch_WorkGiver_Researcher_JobOnThing
        {
            static bool Prefix(Pawn pawn, Thing t, bool forced)
            {
                return AssignedWorkbenchesComp.AllowedToWorkBench(pawn, t);
            }
        }

        //RimWorld.WorkGiver_Researcher
        //public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        [HarmonyPatch(typeof(WorkGiver_Researcher))]
        [HarmonyPatch("HasJobOnThing")]
        class Patch_WorkGiver_Researcher_HasJobOnThing
        {
            static bool Prefix(Pawn pawn, Thing t, bool forced)
            {
                return AssignedWorkbenchesComp.AllowedToWorkBench(pawn, t);
            }
        }


        //[HarmonyPatch(typeof(Pawn), "GetDisabledWorkTypes")]
        //public static class Patch_Pawn_GetDisabledWorkTypes
        //{
        //    public static bool Prefix(ref List<WorkTypeDef> __result, ref bool permanentOnly, Pawn __instance)
        //    {
        //        if (CitizensGameComponent.Instance.CachedDisabledWorks.ContainsKey(__instance))
        //        {
        //            __result = CitizensGameComponent.Instance.CachedDisabledWorks[__instance];

        //            return false;
        //        }

        //        return true;
        //    }
        //}
    }
}
