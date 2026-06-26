using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace Citizens
{

    internal class CitizensSettings : ModSettings
    {
        // just immigrants mode
        public static int moodThreshold = 50;
        public static bool alertUnsuccessfulImmigration  = true;

        public static bool isDependOnMoodAndWealth = false;
        public static IntRange immigrantRange = new(1, 5);
        public static IntRange immigrantTimeToArrive = new(1, 5);
        public static int maxCitizens = 100;
        public static bool allowBanish = true;
        public static float childrenChange = 50;
        public static bool debuffImmigrants = true;
        public static bool isJustMigrants = false;
        public static int skillThreshold = 6;
        public static int opinionThreshold = 20;
        public static bool workbenchAssigment = true;

        private static string temp;
        public static void DoSettingsWindowContents(Rect inRect)
        {
            // TODO: mood slider
            var list = new Listing_Standard { ColumnWidth = (int)inRect.width - 50 };
            list.Begin(inRect);

            list.CheckboxLabeled("Citizens_SettingsIsJustImmigrants".Translate(), ref isJustMigrants, "Citizens_SettingsIsJustImmigrantsTooltip".Translate());
            list.Gap();
            list.GapLine(10);

            moodThreshold = (int)list.SliderLabeled("Citizens_SettingsMoodThreshold".Translate(moodThreshold), moodThreshold, 10, 90, 0.5f, "Citizens_SettingsMoodThresholdTooltip".Translate());
            list.CheckboxLabeled("Citizens_SettingsUnsuccessfulImmigration".Translate(), ref alertUnsuccessfulImmigration, "Citizents_SettingsUnsuccessfulImmigrationTooltip".Translate());
            list.Label("Citizens_SettingsMaxCitizens".Translate(), -1);
            list.IntEntry(ref maxCitizens, ref temp);
            list.Label("Citizens_SettingsImmigrantTimeToArriveDays".Translate(), -1);
            list.IntRange(ref immigrantTimeToArrive, 1, 60);
            list.Label("Citizens_SettingsChildrenChange".Translate(childrenChange), -1);
            childrenChange = list.Slider(childrenChange, 0, 100);
            list.CheckboxLabeled("Citizens_SettingsDebuffImmigrants".Translate(), ref debuffImmigrants, "Citizens_Citizens_SettingsDebuffImmigrantsTooltip".Translate());
            if (debuffImmigrants)
            {
                skillThreshold = (int)list.SliderLabeled("Citizens_SettingsSkillThreshold".Translate(skillThreshold), skillThreshold, 0, 10, 0.5f, "Citizens_SettingsSkillThresholdTooltip".Translate());
            }

            list.CheckboxLabeled("Citizens_SettingsDependOnMoodAndWealth".Translate(), ref isDependOnMoodAndWealth);
            if (isDependOnMoodAndWealth)
            {
                // TODO: add settings
            }
            else
            {
                list.Label("Citizens_SettingsMaxImmigrant".Translate(), -1);
                list.IntRange(ref immigrantRange, 1, 25);
            }

            list.CheckboxLabeled("Citizens_SettingsAllowBanish".Translate(), ref allowBanish, "Citizents_SettingsAllowBanishTooltip".Translate());
            if (allowBanish)
            {
                opinionThreshold = (int)list.SliderLabeled("Citizens_OpinionThreshold".Translate(opinionThreshold), opinionThreshold, -20, 20, 0.5f, "Citizens_OpinionThresholdTooltip".Translate());
            }

            list.CheckboxLabeled("Citizens_SettingsWorkbenchAssigment".Translate(), ref workbenchAssigment);
            
            list.End();
        }

        public override void ExposeData()
        {
            base.ExposeData();

            Scribe_Values.Look(ref isJustMigrants, "isJustMigrants", true);
            Scribe_Values.Look(ref debuffImmigrants, "debuffImmigrants", true);
            Scribe_Values.Look(ref moodThreshold, "moodThreshold", 50);
            Scribe_Values.Look(ref alertUnsuccessfulImmigration, "alertUnsuccessfulImmigration", true);
            Scribe_Values.Look(ref isDependOnMoodAndWealth, "isDependOnMoodAndWealth", false);
            Scribe_Values.Look(ref immigrantRange, "immigrantRange", new IntRange(1, 10));
            Scribe_Values.Look(ref immigrantTimeToArrive, "immigrantTimeToArrive", new IntRange(1, 60));
            Scribe_Values.Look(ref maxCitizens, "maxCitizens", 100);
            Scribe_Values.Look(ref allowBanish, "allowBanish", true);
            Scribe_Values.Look(ref skillThreshold, "allowBanish", 6);
            Scribe_Values.Look(ref opinionThreshold, "opinionThreshold", 20); 
            Scribe_Values.Look(ref workbenchAssigment, "workbenchAssigment", true);
        }
    }
}
