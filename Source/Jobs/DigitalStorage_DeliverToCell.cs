using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using RimWorld;
using Verse;
using Verse.AI;


namespace DigitalStorage
{
    public class JobDriver_DeliverFromStorage : JobDriver
    {
        // Индексы для удобства
        protected TargetIndex StorageInd => TargetIndex.A;
        protected TargetIndex TargetCellInd => TargetIndex.B;
        protected Job_DeliverFromDigitalStorage MyJob => job as Job_DeliverFromDigitalStorage;


        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            // Бронируем склад
            // return pawn.Reserve(job.GetTarget(StorageInd), job, 1, -1, null, errorOnFailed);
            return true;
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);

            Toil withdraw = new Toil();
            withdraw.initAction = () =>
            {
                // Никаких поисков и кастов из LocalTargetInfo!
                // Берем данные напрямую из кастомных полей Job
                Thing withdrawnThing = MyJob.storage.SpawnStoredItem(MyJob.stored, MyJob.count, false, false);
                
                if (withdrawnThing != null)
                    pawn.carryTracker.TryStartCarry(withdrawnThing, MyJob.count);
                else
                    EndJobWith(JobCondition.Incompletable);
            };
            yield return withdraw;

            yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.Touch);
            yield return Toils_Haul.PlaceHauledThingInCell(TargetIndex.B, null, false);


        }
    }

    [DefOf]
    public static class DigitalStorageJobDefOf
    {
        public static JobDef DigitalStorage_DeliverToCell;

        static DigitalStorageJobDefOf()
        {
            // DefOfHelper.EnsureInitializedInRuntime(typeof(DigitalStorageJobDefOf));
        }
    }
}