using Database;
using HarmonyLib;
using Klei.AI;
using STRINGS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static STRINGS.DUPLICANTS.DISEASES;
using static STRINGS.EQUIPMENT.PREFABS.ATMO_SUIT_GLOVES.FACADES;

namespace Unlock_Cheat.MutantPlants.SelfHarvestPatch
{
    [HarmonyPatch(typeof(PlantMutations))]
    public static class PlantMutation_PlantMutations
    {

        [HarmonyPostfix]
        [HarmonyPatch("AddPlantMutation")]
        public static void Postfix(PlantMutation __result)
        {
            __result.ForceSelfHarvestOnGrown();
        }


        //[HarmonyPostfix]
        //[HarmonyPatch(MethodType.Constructor, new Type[] { typeof(ResourceSet) })]
        //public static void Postfix1(PlantMutations __instance)
        //{

        //    PlantMutation plantMutation = new PlantMutation("SelfHarvest", Languages.UI.USERMENUACTIONS.SELFHARVEST.MutationNAME, Languages.UI.USERMENUACTIONS.SELFHARVEST.TOOLTIP);
        //    plantMutation.ForceSelfHarvestOnGrown();
        //    //  plantMutation.originalMutation = true;
        //    __instance.Add(plantMutation);

        //}

    }

    [HarmonyPatch(typeof(WorkChore<Harvestable>), MethodType.Constructor)]
    public static class WorkChore_Harvestable_Constructor
    {
        public static void Postfix(WorkChore<Harvestable> __instance, ChoreType chore_type)
        {
            if (__instance.GetType() != typeof(WorkChore<Harvestable>)) return;
            if (chore_type != Db.Get().ChoreTypes.Harvest) return;

            IStateMachineTarget target = __instance.target;
            if (target == null) return;

            Harvestable harvestable = target.GetComponent<Harvestable>();
            if (harvestable == null) return;

            MutantPlant plant = target.GetComponent<MutantPlant>();
            if (plant == null || plant.IsOriginal) return;

            __instance.AddPrecondition(new Chore.Precondition
            {
                id = "MutantPlantSelfHarvestTimeout",
                description = "自收获计时未到",
                fn = delegate (ref Chore.Precondition.Context context, object data)
                {
                    Klei.AI.Amounts amounts = context.chore.target.gameObject.GetAmounts();
                    AmountInstance oldAge = amounts != null ? amounts.Get(Db.Get().Amounts.OldAge) : null;
                    if (oldAge == null) return true;
                    return oldAge.value >= Mathf.Min(10f, oldAge.GetMax());
                },
                canExecuteOnAnyThread = true
            });
        }
    }

}
