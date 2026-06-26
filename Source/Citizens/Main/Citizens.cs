using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace Citizens
{
    internal class Citizens
    {
        private static readonly Lazy<Citizens> _instance = new(() => new Citizens());

        public static Citizens Instance => _instance.Value;

        public HashSet<Pawn> Pawns = [];

        private Citizens()
        {

        }
    }
}
