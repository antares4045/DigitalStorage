using Verse;
using RimWorld;

namespace DigitalStorage
{
    public class StoredItem : IExposable
    {
        public ThingDef def;
        public ThingDef stuffDef;
        public int count;

        public bool hasQuality;
        public QualityCategory quality;

        public float hpPercent;

        public void ExposeData()
        {
            Scribe_Defs.Look(ref def, "def");
            Scribe_Defs.Look(ref stuffDef, "stuffDef");
            Scribe_Values.Look(ref count, "count", 0);
            Scribe_Values.Look(ref hasQuality, "hasQuality", false);
            Scribe_Values.Look(ref quality, "quality", QualityCategory.Normal);
            Scribe_Values.Look(ref hpPercent, "hpPercent", 1f);
        }
    }
}