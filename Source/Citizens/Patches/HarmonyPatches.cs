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
                    !CitizensGameComponent.Instance.Citizens.Contains(__instance) ||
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
                    CitizensGameComponent.Instance.Citizens.Contains(pawn))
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
                    CitizensGameComponent.Instance.Citizens.Contains(__instance))
                {
                    // TODO: add thought about pawn die only for friend
                    Pawn_CarryTracker pawn_CarryTracker = __instance.ParentHolder as Pawn_CarryTracker;
                    Thing thing;
                    if (pawn_CarryTracker != null && __instance.holdingOwner.TryDrop(__instance, pawn_CarryTracker.pawn.Position, pawn_CarryTracker.pawn.Map, ThingPlaceMode.Near, out thing, null, null, true))
                    {
                        map = pawn_CarryTracker.pawn.Map;
                        spawned = true;
                    }
                    PawnDiedOrDownedThoughtsUtility.RemoveLostThoughts(__instance);
                    PawnDiedOrDownedThoughtsUtility.RemoveResuedRelativeThought(__instance);
                    return false;
                }
                // TODO: here problem, if someone from true colonist die, will be unhappy all citizens:(
                return true;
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
