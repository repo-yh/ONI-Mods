using Database;
using HarmonyLib;
using Klei.AI;
using STRINGS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

    [HarmonyPatch(typeof(Harvestable), "OnMarkedForHarvest")]
    public static class Harvestable_OnMarkedForHarvest
    {
        public static bool Prefix(Harvestable __instance)
        {
            MutantPlant plant = __instance.GetComponent<MutantPlant>();
            if (plant == null || plant.IsOriginal) return true;


            //foreach (string text in plant.MutationIDs)
            //{
            //    if (!Db.Get().PlantMutations.Get(text).forceSelfHarvestOnGrown)
            //    {
            //        return true;
            //    }
            //}

            if (__instance.HasChore())
            {
                __instance.OnCancel(null);
            }
            return false;

        }
    }

}
