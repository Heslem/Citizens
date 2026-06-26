using Citizens.Utils;
using System.Collections.Generic;
using Verse;

namespace Citizens
{
    public class ImmigrantGroup
    {
        private int _endTime;
        private bool _isContinue = false;
        private bool _isReady = false;
        private int _count = 0;
        public void Update()
        {
            if (_isContinue && Find.TickManager.TicksGame > _endTime)
            {
                _isContinue = false;
                _isReady = true;
            }
        }

        public void StartImmigration(int timeToArrive, int count, IntVec3 center)
        {
            if (_isContinue || _isReady)
                return;

            _endTime = Find.TickManager.TicksGame + timeToArrive * 2500;
            _count = count;

            _isContinue = true;
            _isReady = false;
        }

        public bool IsContinue() => _isContinue;

        public bool IsReady() => _isReady;

        

        public List<Pawn> StopImmigration()
        {
            _isContinue = false;
            _isReady = false;

            List<Pawn> pawns = [];
            
            for (int i = 0; i < _count; i++)
            {
                pawns.Add(PawnUtils.GenerateImmigrant());
            }

            return pawns;
        }

        public int GetRemained()
        {
            int remained = _endTime - Find.TickManager.TicksGame;
            return remained > 0 ? remained : 0;
        }
    }
}
