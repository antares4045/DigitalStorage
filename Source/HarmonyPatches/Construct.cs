// using HarmonyLib;
// using RimWorld;
// using Verse;
// using Verse.AI;
// using System.Collections.Generic;
// using System.Linq;
// using System;

// namespace DigitalStorage
// {
//     [HarmonyPatch(typeof(GenConstruct), "BetterThingToDeliverTo")]
//     public static class Patch_BetterThingToDeliverTo_CustomStorage
//     {
//         [HarmonyPostfix]
//         public static void Postfix(IConstructible constructible, Pawn pawn, ref Thing __result)
//         {
//             if (__result != null || pawn?.Map == null) return;

//             // В 1.6 приводим к Thing, чтобы получить деф
//             Thing buildThing = constructible as Thing;
//             if (buildThing == null) return;

//             List<ThingDefCountClass> costList = buildThing.def.costList;
//             if (costList == null) return;

//             foreach (var need in costList)
//             {
//                 // Считаем остаток через внутренний контейнер Frame
//                 int missing = 0;
//                 if (buildThing is Frame frame)
//                 {
//                     int alreadyPresent = frame.GetDirectlyHeldThings()
//                         .Where(x => x.def == need.thingDef)
//                         .Sum(y => y.stackCount);
//                     missing = need.count - alreadyPresent;
//                 }
//                 else
//                 {
//                     missing = need.count;
//                 }

//                 if (missing <= 0) continue;

//                 // Ищем терминал
//                 var storage = pawn.Map.listerBuildings.AllBuildingsColonistOfClass<Building_DigitalStorage>()
//                     .FirstOrDefault(s => s.StoredItems.Any(i => i.def == need.thingDef) && pawn.CanReach(s, PathEndMode.Touch, Danger.Deadly));

//                 if (storage != null)
//                 {
//                     Thing extracted = storage.TryExtractItem(need.thingDef, missing); 
                    
//                     if (extracted != null)
//                     {
//                         __result = extracted;
//                         return;
//                     }
//                 }
//             }
//         }
//     }
// }
