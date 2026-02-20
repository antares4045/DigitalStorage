using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using RimWorld;

namespace DigitalStorage
{
    [StaticConstructorOnStartup]
    static class DigitalStorageInit
    {
        static DigitalStorageInit()
        {
            
            Log.Message($"[DigitalStorage] init!");
            var harmony = new HarmonyLib.Harmony("antares4045.digitalstorage");
            harmony.PatchAll();
        }
    }
}