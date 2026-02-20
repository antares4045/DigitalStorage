// using Verse;
// using RimWorld;
// using Verse.AI;  // для PathEndMode
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using HarmonyLib;
// namespace DigitalStorage
// {
//     public static class DigitalStoragePatch
//     {

//         // ClosestThing_Global Postfix
//         public static void ClosestThingGlobalPostfix(ref Thing __result, IntVec3 root, Map map, ThingRequest thingReq)
//         {
//             if (__result != null) return;
//             if (thingReq.singleDef == null) return;

//             foreach (var storage in map.listerBuildings.AllBuildingsColonistOfClass<Building_DigitalStorage>())
//             {
//                 foreach (var stored in storage.StoredItems)
//                 {
//                     if (stored.def == thingReq.singleDef)
//                     {
//                         var fakeThing = ThingMaker.MakeThing(stored.def);
//                         fakeThing.stackCount = stored.count;
//                         __result = fakeThing;
//                         Log.Message($"[DigitalStorage] ClosestThing_Global returned virtual {stored.def.label}");
//                         return;
//                     }
//                 }
//             }
//         }
//     }
// }