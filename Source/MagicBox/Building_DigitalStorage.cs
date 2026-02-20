using System.Collections.Generic;
using System.Linq;
using Verse;
using RimWorld;
using UnityEngine;
using System;

namespace DigitalStorage
{
    public class Building_DigitalStorage : Building_Storage
    {
        public List<StoredItem> StoredItems => storedItems;
        public int TotalCount => storedItems.Sum(x => x.count);
        private List<StoredItem> storedItems = new();

        public int GetStoredCount(ThingDef def)
        {
            return storedItems
                .Where(x => x.def == def)
                .Sum(x => x.count);
        }

        public override void Notify_ReceivedThing(Thing newThing)
        {
            base.Notify_ReceivedThing(newThing);

            if(newThing.IsForbidden(this.Faction))
                return;
            
            if (!GetStoreSettings().AllowedToAccept(newThing))
                return;

            AddThingToDigitalStorage(newThing);
            newThing.Destroy();
        }

        private void AddThingToDigitalStorage(Thing thing)
        {
            float hpPercent = (float)thing.HitPoints / thing.MaxHitPoints;

            thing.TryGetQuality(out QualityCategory qc);
            bool hasQuality = thing.TryGetComp<CompQuality>() != null;

            var existing = storedItems.FirstOrDefault(s =>
                s.def == thing.def &&
                s.stuffDef == thing.Stuff &&
                s.hasQuality == hasQuality &&
                (!hasQuality || s.quality == qc) &&
                Mathf.Abs(s.hpPercent - hpPercent) < 0.01f
            );

            if (existing != null)
            {
                existing.count += thing.stackCount;
            }
            else
            {
                storedItems.Add(new StoredItem
                {
                    def = thing.def,
                    stuffDef = thing.Stuff,
                    count = thing.stackCount,
                    hasQuality = hasQuality,
                    quality = qc,
                    hpPercent = hpPercent
                });
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref storedItems, "storedItems", LookMode.Deep);
        }
    

        // public override IEnumerable<Gizmo> GetGizmos()
        // {
        //     foreach (var g in base.GetGizmos())
        //         yield return g;

        //     if (Prefs.DevMode)
        //     {
        //         yield return new Command_Action
        //         {
        //             defaultLabel = "Debug: spawn first item",
        //             action = 
        //             delegate
        //             {
        //                 if (storedItems.Any())
        //                 {
        //                     SpawnStoredItem(storedItems[0], 1);
        //                 }
        //             }
        //         };
        //     }
        // }

        public Thing TryExtractItem(ThingDef def, int count, bool spawn=true, bool forbid=false) 
        {
            foreach (var stored in storedItems)
            {
                if (stored.def == def)
                {
                    return SpawnStoredItem(stored, count, spawn, forbid);
                }
            }

            return null;
        }

        public Thing SpawnStoredItem(StoredItem stored, int countToSpawn, bool spawn=true, bool forbid=false)
        {
            if (stored.count <= 0)
                return null;



            int spawnCount = Mathf.Min(
                countToSpawn 
                , stored.count 
                // , stored.def.stackLimit
                );
            

            Thing thing = ThingMaker.MakeThing(stored.def, stored.stuffDef);
            thing.stackCount = spawnCount;
            

            if (stored.hasQuality)
            {
                thing.TryGetComp<CompQuality>()?.SetQuality(
                    stored.quality,
                    ArtGenerationContext.Outsider
                );
            }

            thing.HitPoints = Mathf.RoundToInt(stored.hpPercent * thing.MaxHitPoints);
            
            thing.SetForbidden(forbid);

            if(spawn)
                GenPlace.TryPlaceThing(
                    thing,
                    InteractionCell,
                    Map,
                    ThingPlaceMode.Near
                );
            

            stored.count -= spawnCount;

            if (stored.count <= 0)
                storedItems.Remove(stored);

            return thing;
        }



    }
}