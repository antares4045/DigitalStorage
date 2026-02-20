// using HarmonyLib;
// using RimWorld;
// using Verse;
// using System.Collections.Generic;
// using System.Linq;

// namespace DigitalStorage
// {
//     [HarmonyPatch(typeof(TradeUtility), "PlayerHasAnyThing")]
//     public static class Patch_TradeUtility_PlayerHasAnyThing
//     {
//         public static void Postfix(ref bool __result, ThingDef td, Faction faction)
//         {
//             if (__result) return; // если уже есть физические предметы, не трогаем

//             var map = Find.CurrentMap;
//             if (map == null) return;

//             foreach (var storage in map.listerBuildings.AllBuildingsColonistOfClass<Building_DigitalStorage>())
//             {
//                 if (storage.GetStoredCount(td) > 0)
//                 {
//                     __result = true;
//                     return;
//                 }
//             }
//         }
//     }
// }