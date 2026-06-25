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



        public static int maxAge = 80;
        public static int minAge = 18;
        public static int currentEpoch;

        private static string temp;
        public static void DoSettingsWindowContents(Rect inRect)
        {
            // TODO: mood slider
            var list = new Listing_Standard { ColumnWidth = (int)inRect.width - 50 };
            list.Begin(inRect);

            list.CheckboxLabeled("Citizens_SettingsIsJustImmigrants".Translate(), ref isJustMigrants, "Citizens_SettingsIsJustImmigrantsTooltip".Translate());
            list.Gap();
            list.GapLine(10);

            list.Label("Citizens_SettingsMoodThreshold".Translate(), -1, "Citizens_SettingsMoodThresholdTooltip".Translate());
            moodThreshold = (int)list.Slider(moodThreshold, 10, 90);
            list.CheckboxLabeled("Citizens_SettingsUnsuccessfulImmigration".Translate(), ref alertUnsuccessfulImmigration, "Citizents_SettingsUnsuccessfulImmigrationTooltip".Translate());
            list.Label("Citizens_SettingsMaxCitizens".Translate(), -1);
            list.IntEntry(ref maxCitizens, ref temp);
            list.Label("Citizens_SettingsImmigrantTimeToArriveDays".Translate(), -1, "Citizens_SettingsImmigrantTimeToArriveDaysTooltip".Translate());
            list.IntRange(ref immigrantTimeToArrive, 1, 60);
            list.Label("Citizens_SettingsChildrenChange".Translate(), -1, "Citizens_SettingsChildrenChangeTooltip".Translate());
            childrenChange = list.Slider(childrenChange, 0, 100);
            list.CheckboxLabeled("Citizens_SettingsDebuffImmigrants".Translate(), ref debuffImmigrants, "Citizens_Citizens_SettingsDebuffImmigrantsTooltip".Translate());
            if (debuffImmigrants)
            {
                skillThreshold = (int)list.SliderLabeled("Citizens_SettingsSkillThreshold".Translate(skillThreshold), skillThreshold, 0, 10, 1, "Citizens_SettingsSkillThresholdTooltip".Translate());
            }

            list.CheckboxLabeled("Citizens_SettingsDependOnMoodAndWealth".Translate(), ref isDependOnMoodAndWealth, "Citizents_SettingsDependOnMoodAndWealthTooltip".Translate());
            if (isDependOnMoodAndWealth)
            {
                // TODO: add settings
            }
            else
            {
                list.Label("Citizens_SettingsMaxImmigrant".Translate(), -1, "Citizens_SettingsMaxImmigrantTooltip".Translate());
                list.IntRange(ref immigrantRange, 1, 25);
            }

            list.CheckboxLabeled("Citizens_SettingsAllowBanish".Translate(), ref allowBanish, "Citizents_SettingsAllowBanishTooltip".Translate());
            
            if (isJustMigrants)
            {
                list.Gap();
                list.GapLine(10);
                list.Label("MFM_SettingsMinAge".Translate() + " : " + minAge);
                minAge = (int)list.Slider(minAge, 10, 100);
                list.Label("MFM_SettingsMaxAge".Translate() + " : " + maxAge);
                maxAge = (int)list.Slider(maxAge, 10, 100);

                list.Label("MFM_SettingsCurrentEpoch".Translate() + " : ");
                if (list.RadioButton("MFM_SettingsCurrentEpochAuto".Translate(), currentEpoch == 0))
                {
                    currentEpoch = 0;
                }
                if (list.RadioButton("MFM_SettingsCurrentEpochMedieval".Translate(), currentEpoch == 1))
                {
                    currentEpoch = 1;
                }
                if (list.RadioButton("MFM_SettingsCurrentEpochModern".Translate(), currentEpoch == 2))
                {
                    currentEpoch = 2;
                }
            }

            list.End();
        }

        public override void ExposeData()
        {
            base.ExposeData();

            Scribe.EnterNode("citizens");
            
            Scribe_Values.Look(ref isJustMigrants, "isJustMigrants", true);
            Scribe_Values.Look(ref isJustMigrants, "debuffImmigrants", true);
            Scribe_Values.Look(ref moodThreshold, "moodThreshold", 50);
            Scribe_Values.Look(ref alertUnsuccessfulImmigration, "alertUnsuccessfulImmigration", true);
            Scribe_Values.Look(ref isDependOnMoodAndWealth, "isDependOnMoodAndWealth", false);
            Scribe_Values.Look(ref immigrantRange, "immigrantRange", new IntRange(1, 10));
            Scribe_Values.Look(ref immigrantTimeToArrive, "immigrantTimeToArrive", new IntRange(1, 60));
            Scribe_Values.Look(ref maxCitizens, "maxCitizens", 100);
            Scribe_Values.Look(ref allowBanish, "allowBanish", true);
            Scribe_Values.Look(ref skillThreshold, "allowBanish", 6);
            

            Scribe_Values.Look(ref currentEpoch, "currentEpoch");
            Scribe.ExitNode();
        }
    }
}
