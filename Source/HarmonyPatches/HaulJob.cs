using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;
using System.Collections.Generic;
using System.Data;

namespace DigitalStorage
{
    public static class HaulUtils
    {
        public static bool HaulAny(Pawn pawn, LocalTargetInfo target, Dictionary<ThingDef, int> items, ref Job __result)
        {
            
            foreach (var storage in pawn.Map.listerBuildings
                        .AllBuildingsColonistOfClass<Building_DigitalStorage>())
            {
                if(storage.IsForbidden(pawn))
                    continue;

                foreach (var stored in storage.StoredItems)
                {
                    if (stored.count <= 0 || !items.ContainsKey(stored.def))
                        continue;

                    // Thing item = storage.SpawnStoredItem(stored, cost[stored.def], true, false);

                    var job = new Job_DeliverFromDigitalStorage(
                        DigitalStorageJobDefOf.DigitalStorage_DeliverToCell, 
                        storage, 
                        target
                    );

                    job.storage = storage;           
                    job.stored = stored; 
                    job.count = items[stored.def];
                    
                    __result = job;
                    return true;
                }
            }
                
            return false;
        }
        public static void ConstructDeliverResourcesPostfix(Pawn pawn, Thing t, ref Job __result)
        {
            // Log.Message($"[DigitalStorage] WorkGiver_ConstructDeliverResourcesToBlueprints JobOnThing {t.def.label}");

            if (__result != null)
              return;
            
            if (t.Map == null || t.Map != pawn.Map)
                return;
            
            List<ThingDefCountClass> needed;


            if (t is Blueprint)
            {
                needed = (t as Blueprint).TotalMaterialCost();
            }else if(t is Frame)
            {
                needed = (t as Frame).TotalMaterialCost();
            }
            else
            {
                return;
            }


            Dictionary<ThingDef, int> cost = new Dictionary<ThingDef, int>();

            foreach(var entry in needed)
            {   
                cost[entry.thingDef] = entry.count;
            }
            
            if (HaulUtils.HaulAny(pawn, t.Position, cost, ref __result))
                return;
                
        }
    }

    
    // [HarmonyPatch(typeof(WorkGiver_DoBill), "JobOnThing")]
    // public static class Patch_WorkGiver_DoBill_JobOnThing
    // {
    //     static void Postfix(Pawn pawn, Thing thing, bool forced, ref Job __result)
    //     {
    //         Log.Message($"[DigitalStorage] WorkGiver_DoBill JobOnThing {thing.def.label}");

    //     }
    // }

    [HarmonyPatch(typeof(WorkGiver_ConstructDeliverResourcesToBlueprints), "JobOnThing")]    
    public static class Patch_WorkGiver_Haul_ConstructDeliverResourcesToBlueprints
    {
        static void Postfix(Pawn pawn, Thing t, ref Job __result)
        {
            HaulUtils.ConstructDeliverResourcesPostfix(pawn, t, ref __result);
        }
    }

    [HarmonyPatch(typeof(WorkGiver_ConstructDeliverResourcesToFrames), "JobOnThing")]    
    public static class Patch_WorkGiver_Haul_ConstructDeliverResourcesToFrames
    {
        static void Postfix(Pawn pawn, Thing t, ref Job __result)
        {
            HaulUtils.ConstructDeliverResourcesPostfix(pawn, t, ref __result);
        }
    }
    

    [HarmonyPatch(typeof(JobGiver_Haul), "TryGiveJob")]
    public static class Patch_JobGiver_Haul_TryGiveJob
    {
        static void Postfix(Pawn pawn, ref Job __result)
        {
            
            Log.Message($"[DigitalStorage] here!");
        }
    }
}