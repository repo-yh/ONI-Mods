using HarmonyLib;
using Klei.AI;
using PeterHan.PLib.Options;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Unlock_Cheat.MutantPlants
{
    internal class MutantPlantPatches
    {

        private static void OnRefreshUserMenu(MutantPlant mutant)
        {
            KPrefabID kprefabID;
            if (mutant != null && mutant.TryGetComponent<KPrefabID>(out kprefabID))
            {

                if ( (mutant.IsOriginal && !kprefabID.HasTag(GameTags.PlantBranch)) || kprefabID.HasTag(GameTags.Seed) || kprefabID.HasTag(GameTags.CropSeed) || 
                    (kprefabID.HasTag(GameTags.MutatedSeed)  && (SingletonOptions<Options>.Instance.MutantPlant_Mult  )))
                {

                    PlantMutationOptionsController panel = mutant.FindOrAddComponent<PlantMutationOptionsController>();
                    if (panel != null)
                    {
                        bool isOpen = panel.IsPanelOpen;
                        KIconButtonMenu.ButtonInfo button = new KIconButtonMenu.ButtonInfo("action_select_research", isOpen ? Languages.UI.USERMENUACTIONS.MUTATORMENU.CLOSENAME : Languages.UI.USERMENUACTIONS.MUTATORMENU.OPENNAME, new System.Action(panel.Toggle), global::Action.NumActions, null, null, null,
isOpen ? Languages.UI.USERMENUACTIONS.MUTATORMENU.CLOSETOOLTIP : Languages.UI.USERMENUACTIONS.MUTATORMENU.OPENTOOLTIP, true);
                        Game.Instance.userMenu.AddButton(mutant.gameObject, button, 1f);
                    }

                    }

                    if (!mutant.IsOriginal && !mutant.IsIdentified)
                {
                        KIconButtonMenu.ButtonInfo button2 = new KIconButtonMenu.ButtonInfo("action_select_research", Languages.UI.USERMENUACTIONS.IDENTIFY_MUTATION.NAME, new System.Action(mutant.IdentifyMutation), global::Action.NumActions, null, null, null, Languages.UI.USERMENUACTIONS.IDENTIFY_MUTATION.TOOLTIP, true);
                    Game.Instance.userMenu.AddButton(mutant.gameObject, button2, 1f);
                }
                }
            }
       
        private static void OnCopySettings(MutantPlant newdata,object data)
        {
            GameObject gameObject = (GameObject)data;
            bool flag = !(gameObject == null);
            if (flag)
            {
                MutantPlant component = gameObject.GetComponent<MutantPlant>();
                bool flag2 = !(component == null);             
                if (flag2)
                {

                    KPrefabID prefab =  gameObject.GetComponent<KPrefabID>();
                    KPrefabID prefab1 = newdata.GetComponent<KPrefabID>();


                    if (prefab == null || prefab1 == null || prefab.PrefabID() != prefab1.PrefabID())
                    {
                        return;
                    }


                    //newdata.SetSubSpecies(component.MutationIDs);
                    //newdata.ApplyMutator();
                    component.CopyMutationsTo(newdata);
                    newdata.ApplyMutations();
                    MutantPlantExtensions.DiscoverSilentlyAndIdentifySubSpecies(newdata.GetSubSpeciesInfo());

                }
            }
        }
        // 弱引用表：key=实例，value=订阅 handle 数组；实例被 GC 回收时条目自动消失，不持有对象强引用
        public static readonly ConditionalWeakTable<MutantPlant, int[]> Handlers = new();
        private static readonly Action<object, object> OnCopySettingsDelegate = delegate (object component, object data)
        {
            MutantPlantPatches.OnCopySettings((MutantPlant)component, data);

        };

        private static readonly Action<object, object> OnRefreshUserMenuDelegate = delegate (object component, object data)
        {
            MutantPlantPatches.OnRefreshUserMenu((MutantPlant)component);
        };

        [HarmonyPatch(typeof(MutantPlant), "OnPrefabInit")]
        public static class MutantPlant_OnSpawn
        {

            public static void Postfix(MutantPlant __instance)
            {
                int h1 = __instance.Subscribe(493375141, MutantPlantPatches.OnRefreshUserMenuDelegate, __instance);
                int h2 = __instance.Subscribe(-905833192, MutantPlantPatches.OnCopySettingsDelegate, __instance);
                Handlers.AddOrUpdate(__instance, [h1, h2]);
            }
        }

        [HarmonyPatch(typeof(MutantPlant), "OnCleanUp")]
        public static class MutantPlant_OnCleanUp
        {
            public static void Prefix(MutantPlant __instance)
            {
                int[] val = null;

                if (Handlers.TryGetValue(__instance, out val))
                {
                    foreach (var item in val)
                    {
                        __instance.Unsubscribe(item);
                    }
                    Handlers.Remove(__instance);
                }
            }
        }


        [HarmonyPatch(typeof(PlantMutation), "ApplyFunctionalTo")]
        public static class PlantMutation_ApplyFunctionalTo
        {
            public static void Postfix(PlantMutation __instance, MutantPlant target)
            {

                SeedProducer component = target.GetComponent<SeedProducer>();

                if (component != null && component.seedInfo.productionType == SeedProducer.ProductionType.Sterile)
                {
                    component.Configure(component.seedInfo.seedId, SeedProducer.ProductionType.Harvest, 1);
                }

            }
        }


        [HarmonyPatch(typeof(Crop), "SpawnAndGetSomeFruit")]
        public static class Crop_SpawnAndGetSomeFruit
        {
            public static void Postfix(Crop __instance, Tag cropID, GameObject __result)
            {
                if (__result == null)
                    return;

                if (!__instance.gameObject.TryGetComponent<SeedProducer>(out var seedProducer))
                    return;

                if (seedProducer.seedInfo.productionType != SeedProducer.ProductionType.Crop)
                    return;

                if (!__result.TryGetComponent<MutantPlant>(out var targetPlant) || !targetPlant.IsOriginal)
                    return;

                if (__instance.gameObject.TryGetComponent<MutantPlant>(out var sourcePlant) && !sourcePlant.IsOriginal)
                {
                    sourcePlant.CopyMutationsTo(targetPlant);
                }


            }
        }


        [HarmonyPatch(typeof(PlantMutation), "GetTooltip")]
        public static class PlantMutation_GetTooltip
        {
            public static void Prefix(PlantMutation __instance, ref bool __state)
            {
                if (!__instance.originalMutation)
                {
                    __state = false;
                    __instance.originalMutation = true;
                }
            }
            public static void Postfix(PlantMutation __instance, bool __state)
            {
                if (!__state)
                {
                    __instance.originalMutation = false;
                }
            }
        }


        [HarmonyPatch(typeof(PlantMutation), "AttributeModifier")]
        public static class PlantMutation_AttributeModifier
        {
            public static void Prefix(PlantMutation __instance, Klei.AI.Attribute attribute, ref float amount)
            {
                if (attribute == Db.Get().PlantAttributes.MinRadiationThreshold || attribute == Db.Get().PlantAttributes.MinLightLux)
                {

                    amount = 0;
                }
            }
        }


    }
}
