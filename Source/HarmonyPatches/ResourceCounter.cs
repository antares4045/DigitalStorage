// using HarmonyLib;
// using Verse;
// using RimWorld;

// namespace DigitalStorage
// {

//     [HarmonyPatch(typeof(ResourceCounter), "GetCount")]
//     public static class Patch_ResourceCounter_GetCount
//     {
//         public static void Postfix(
//             ResourceCounter __instance,
//             ThingDef resourceDef,
//             ref int __result)
//         {
//             var map = Traverse.Create(__instance)
//                 .Field("map")
//                 .GetValue<Map>();

//             if (map == null)
//                 return;

//             foreach (var building in map.listerBuildings
//                 .AllBuildingsColonistOfClass<Building_DigitalStorage>())
//             {
//                 __result += building.GetStoredCount(resourceDef);
//             }
//         }
//     }
// }