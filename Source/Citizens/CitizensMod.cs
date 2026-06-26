using UnityEngine;
using Verse;

namespace Citizens
{
    [StaticConstructorOnStartup]
    internal class CitizensMod : Mod
    {
        public CitizensMod(ModContentPack content) : base(content)
        {
            GetSettings<CitizensSettings>();
        }

        public override string SettingsCategory()
        {
            return "Citizens".Translate();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            CitizensSettings.DoSettingsWindowContents(inRect);
        }
    }
}
