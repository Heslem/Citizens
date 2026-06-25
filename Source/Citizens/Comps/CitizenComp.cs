using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace Citizens
{
    internal class CitizenComp : ThingComp
    {
        // <xpath>*/*[category="Pawn"]/comps</xpath>
        // I need only colonist, not animals and etc.

        public Pawn Citizen { get { return (Pawn)parent; } }

        public bool isCitizen = false;
        public int money = 0;
        public bool _isFirstInit = true;

        private CitizensGameComponent _cgc;

        public CitizenComp()
        {
        }

        public override void PostExposeData()
        {
            base.PostExposeData();

            Scribe_Values.Look(ref isCitizen, "isCitizen", false);
            Scribe_Values.Look(ref money, "money", 0);
            Scribe_Values.Look(ref _isFirstInit, "isFirstInit", true); 
        }

        public override void Initialize(CompProperties props)
        {
            base.Initialize(props);

            _cgc = CitizensGameComponent.Instance;
            
        }

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            if (_isFirstInit)
            {
                if (_cgc.Citizens.Contains(Citizen))
                {
                    isCitizen = true;
                    // TODO: settings
                    money = Rand.Range(0, 1000);
                }
                _isFirstInit = false;
            }
            else if (isCitizen)
            {
                _cgc.Citizens.Add(Citizen);
            }



        }

        public override void PostPostMake()
        {
            base.PostPostMake();
        }

        public override void CompTick()
        {
            base.CompTick();
            if (isCitizen)
            {
            }

            
        }

        public override string CompInspectStringExtra()
        {
            if (isCitizen)
            {
                // TODO: translate
                return $"Money {money}";
            }
            return base.CompInspectStringExtra();
        }
    }
}
