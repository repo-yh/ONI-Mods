using HarmonyLib;
using KMod;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Storage_Isolation
{
    public class Storage_Patch
    {

        [HarmonyPatch(typeof(Storage))]
        [HarmonyPatch("SetDefaultStoredItemModifiers")]
        public static class Storage_SetDefaultStoredItemModifierse_Patch
        {
            public static bool Prefix(ref List<Storage.StoredItemModifier> ___defaultStoredItemModifers)
            {
                ___defaultStoredItemModifers = defaultStoredItemModifiers;
                return false;
            }
        }

        [HarmonyPatch(typeof(Storage))]
        [HarmonyPatch("OnSpawn")]
        public static class Storage_OnSpawn_Patch
        {
            public static bool Prefix(Storage __instance, ref List<Storage.StoredItemModifier> ___defaultStoredItemModifers)
            {
                FoodStorage cmp = __instance.GetComponent<FoodStorage>();
                if (cmp != null) {

                    foreach (GameObject item in __instance.items)
                    {
                        Storage.MakeItemPreserved(item, false, true);
                        Storage.MakeItemSealed(item, false, true);
                        Storage.MakeItemTemperatureInsulated(item, false, true);
                    }
                }
                else
                {
                    ___defaultStoredItemModifers = defaultStoredItemModifiers;
                }
                return true;
            }
        }

        public static List<Storage.StoredItemModifier> defaultStoredItemModifiers = new List<Storage.StoredItemModifier>
                {
                    Storage.StoredItemModifier.Hide,     // 隐藏贴图
                    Storage.StoredItemModifier.Seal,     // 升华
                    Storage.StoredItemModifier.Insulate, // 隔热
                    Storage.StoredItemModifier.Preserve  // 腐烂
                };
        // 小动物蛋 存储箱内失活
        //private void UpdateIncubationState(bool stored, EggIncubator incubator)
        //{
        //    this.incubator = incubator;
        //    base.smi.sm.inIncubator.Set(incubator != null, base.smi, false);
        //    bool flag = stored && !incubator;
        //    base.smi.sm.isSuppressed.Set(flag, base.smi, false);
        //    Operational operational = (incubator ? incubator.GetComponent<Operational>() : null);
        //    bool flag2 = incubator && (operational == null || operational.IsOperational);
        //    base.smi.sm.incubatorIsActive.Set(flag2, base.smi, false);
        //}
    }
}
