using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace Citizens.Windows
{
    internal class CitizensWindow : Window
    {
        public override Vector2 InitialSize => new (860, 540);

        public CitizensWindow()
        {
            base.preventCameraMotion = false;
            base.forcePause = false;
            base.draggable = true;
            base.focusWhenOpened = true;
            base.layer = WindowLayer.GameUI;
            base.resizeable = true;
            base.closeOnClickedOutside = false;
            base.doCloseX = true;
        }

        public override void DoWindowContents(Rect inRect)
        {
            float y = inRect.y;
            Text.Font = GameFont.Medium;
            Text.Anchor = TextAnchor.MiddleCenter;
            
            Widgets.Label(new Rect(0, y, inRect.width, 42), "CitizensModLabel".Translate());
            y += 42;
            Text.Anchor = TextAnchor.UpperLeft;
            Text.Font = GameFont.Small;
            Widgets.Label(new Rect(0, y, inRect.width, 30), "Test");
            y += 30;
            Widgets.ButtonText(new Rect(0, y, 120, 30), "OK".Translate());
            y += 30;
            
            CitizensGameComponent cgc = CitizensGameComponent.Instance;

            HashSet<Pawn> pawns = cgc.Citizens;

            foreach (Pawn pawn in pawns)
            {
                if (Widgets.ButtonText(new Rect(0, y, 150, 20), pawn.Name.ToStringFull, false))
                {
                    CameraJumper.TryJump(pawn);
                }

                Widgets.Label(new Rect(165, y, 80, 20), $"Money {pawn.GetComp<CitizenComp>().money}");
                Widgets.Label(new Rect(165 + 95, y, 230, 20), $"The most skill: {pawn.skills.skills.MaxBy(s => s.Level).def.skillLabel}");

                y += 25;
            }

            
        }
    }
}
