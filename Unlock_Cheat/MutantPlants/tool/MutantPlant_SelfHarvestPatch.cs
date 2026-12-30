using Database;
using HarmonyLib;
using Klei.AI;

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

    [HarmonyPatch(typeof(Harvestable), "OnMarkedForHarvest")]

    public static class Harvestable_OnMarkedForHarvest
    {

        public static void Postfix(Harvestable __instance)
        {
            MutantPlant plant = __instance.GetComponent<MutantPlant>();
            if (plant == null || plant.IsOriginal) return;

            if (__instance.chore == null) return;

            __instance.chore.AddPrecondition(new Chore.Precondition
            {
                id = "MutantPlantSelfHarvestTimeout",
                description = "自动收获跳过",
                fn = delegate (ref Chore.Precondition.Context context, object data)
                {
                    Klei.AI.Amounts amounts = context.chore.target.gameObject.GetAmounts();
                    AmountInstance oldAge = amounts != null ? amounts.Get(Db.Get().Amounts.OldAge) : null;
                    if (oldAge == null) return true;
                    return oldAge.value >= 10f;
                },
                canExecuteOnAnyThread = true
            });
        }
    }

}
