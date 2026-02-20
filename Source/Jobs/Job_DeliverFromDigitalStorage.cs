using Verse;
using Verse.AI;

namespace DigitalStorage
{
    public class Job_DeliverFromDigitalStorage : Job
    {
        // Ваши кастомные данные
        public Building_DigitalStorage storage;
        public StoredItem stored;        

        public Job_DeliverFromDigitalStorage() : base() { }

        public Job_DeliverFromDigitalStorage(JobDef def, LocalTargetInfo targetA, LocalTargetInfo targetB) 
            : base(def, targetA, targetB) { }

        // public override void ExposeData()
        // {
        //     base.ExposeData();
            
        //     Scribe_References.Look(ref storage, "storage");
        //     Scribe_Defs.Look(ref stored, "stored");
        // }
    }
}