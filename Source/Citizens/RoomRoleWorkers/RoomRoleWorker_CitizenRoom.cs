using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace Citizens
{
    internal class RoomRoleWorker_CitizenRoom : RoomRoleWorker
    {
        
        public override float GetScore(Room room)
        {
            int num = 0;
            var allContainedThings = room.ContainedAndAdjacentThings;
            foreach (var thing in allContainedThings)
            {
                var building_Bed = thing as Building_Bed;
                if (building_Bed?.def.building.bed_humanlike == true)
                {
                    if (building_Bed.ForPrisoners) return 0;

                    var ownerList = building_Bed.OwnersForReading;
                    if (ownerList == null) return 0;
                    if (ownerList.Count == 0) return 0;
                    Pawn bedOwner = ownerList[0];
                    if (bedOwner == null) return 0;

                    if (bedOwner.GetComp<CitizenComp>().isCitizen)
                    {
                        
                        num++;
                    }
                }
            }
            if (num < 1) return 0;
            return num * 110000;
        }
    }
}
