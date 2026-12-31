using System;
using HarmonyLib;
using Klei.AI;
using UnityEngine;

namespace Unlock_Cheat.IncubationMonitorPatch
{
    internal class IncubationMonitor_Patch
    {
        // 原版 -1f/60f 点/秒；Rate 为目标速率；差值为箱子内蛋的额外修正
        // 选项为 6000 时不注册本 patch（见 Load.cs），这里不额外处理等值情况
        private static readonly float Rate = -1f / 60f * 6000f / Unlock_Cheat.Options.EggSuppressedTime;

        private static readonly float Extra = Rate - (-1f / 60f);

        private static readonly Effect BoxEffect = CreateBoxEffect();

        private static Effect CreateBoxEffect()
        {
            Effect effect = new Effect("UnlockCheat_IncubationSuppressed_Box", "", "", 0f, show_in_ui: false, trigger_floating_text: false, is_bad: true);
            effect.Add(new AttributeModifier(Db.Get().Amounts.Viability.deltaAttribute.Id, Extra));
            return effect;
        }

        /// <summary>
        /// 按蛋当前是否位于普通存储箱，统一刷新额外的失活修正效果。
        /// </summary>
        internal static void RefreshBoxEffect(IncubationMonitor.Instance instance)
        {
            Storage storage = instance.GetStorage();
            bool inBox = storage != null
                && storage.GetComponent<EggIncubator>() == null
                && !storage.HasTag(GameTags.BaseMinion);

            Effects effects = instance.GetComponent<Effects>();
            if (inBox)
            {
                effects.Add(BoxEffect, should_save: false);
            }
            else
            {
                effects.Remove(BoxEffect);
            }
        }

        [HarmonyPatch(typeof(IncubationMonitor.Instance), nameof(IncubationMonitor.Instance.OnStore))]
        public class IncubationMonitor_OnStore
        {
            public static void Postfix(IncubationMonitor.Instance __instance, object data)
            {
                RefreshBoxEffect(__instance);
            }
        }

        [HarmonyPatch(typeof(Storage), nameof(Storage.OnSpawn))]
        public class Storage_OnSpawn
        {
            public static void Postfix(Storage __instance)
            {
                __instance.Subscribe((int)GameHashes.OnStorageChange, OnStorageChangeData, __instance);
            }

            private static void OnStorageChangeData(object context, object data)
            {
                if (!(data is GameObject go))
                {
                    return;
                }
                if (!(context is Storage storage) || storage.items.Contains(go))
                {
                    return;
                }
                if (!go.HasTag(GameTags.Egg))
                {
                    return;
                }
                IncubationMonitor.Instance monitor = go.GetSMI<IncubationMonitor.Instance>();
                if (monitor == null)
                {
                    return;
                }
                Effects effects = go.GetComponent<Effects>();
                if (effects == null)
                {
                    return;
                }
                effects.Remove(BoxEffect);
            }
        }
    }
}
