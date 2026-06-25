using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace Citizens
{
    public class CitizensGameComponent : GameComponent
    {
        private Game _game;
        public static CitizensGameComponent Instance;

        public HashSet<Pawn> Citizens = [];

        internal ImmigrantGroup Immigrants { get; private set; }

        public CitizensGameComponent()
        {
            Instance = this;
        }
        
        public CitizensGameComponent(Game game)
        {
            _game = game;
            Instance = this;
            Immigrants = new ImmigrantGroup();
        }

        public override void LoadedGame()
        {

        }

        public override void StartedNewGame()
        {

        }

        public override void GameComponentTick()
        {
            Immigrants.Update();
            if (Immigrants.IsReady())
            {
                List<Pawn> pawns = Immigrants.StopImmigration();
                SpawnImmigrant(Find.CurrentMap, pawns);
            }
        }

        private void SpawnImmigrant(Map map, List<Pawn> pawns)
        {
            
            var loc = CellFinder.RandomClosewalkCellNear(default, map, 5);
            foreach (var immigrant in pawns)
            {
                Citizens.Add(immigrant);
                // TODO: bug. they can spawn in deep ocean
                GenSpawn.Spawn(immigrant, loc, map);
            }

            // TODO: find better way to send letters
            Find.LetterStack.ReceiveLetter(
            "Citizens_ImmigrantsArriveLetter".Translate(),
            "Citizens_ImmigrantsArriveLetterDesc".Translate(pawns.Count),
            LetterDefOf.PositiveEvent, pawns);
        }

        public override void ExposeData()
        {
            base.ExposeData();

            // TODO: it make error, but everythings alright in game. Find way to save pawns into scribe.
            //Scribe_Collections.Look(ref Citizens, "citizens", LookMode.Deep);
        }
    }
}
