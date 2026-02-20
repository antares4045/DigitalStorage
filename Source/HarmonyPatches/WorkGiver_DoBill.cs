// using HarmonyLib;
// using RimWorld;
// using Verse;
// using System.Collections.Generic;
// using System.Linq;

// namespace DigitalStorage
// {
//     [HarmonyPatch(typeof(WorkGiver_DoBill), "TryFindBestBillIngredients")]
//     public static class Patch_WorkGiver_DoBill_TryFindBestBillIngredients
//     {
//         public static void Postfix(ref List<Thing> chosen, IBillGiver billGiver, Pawn pawn, Bill bill)
//         {
//             var map = billGiver.Map;
//             if (map == null) return;

//             // Для каждого рецепта проверяем виртуальные склады
//             foreach (var storage in map.listerBuildings.AllBuildingsColonistOfClass<Building_DigitalStorage>())
//             {
//                 foreach (var stored in storage.StoredItems)
//                 {
//                     // если рецепт требует этот ThingDef
//                     if (bill.ingredientFilter.Allows(stored.def))
//                     {
//                         // создаём временный объект-замену для крафта
//                         var fakeThing = ThingMaker.MakeThing(stored.def);
//                         fakeThing.stackCount = stored.count;
//                         chosen.Add(fakeThing);
//                     }
//                 }
//             }
//         }
//     }
// }