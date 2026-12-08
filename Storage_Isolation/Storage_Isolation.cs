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
            public static bool Prefix(ref List<Storage.StoredItemModifier> ___defaultStoredItemModifers)
            {
                ___defaultStoredItemModifers = defaultStoredItemModifiers;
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




        [HarmonyPatch(typeof(FoodStorage))]
        [HarmonyPatch("OnSpawn")]
        public static class FoodStorage_OnSpawn_Patch
        {
            public static bool Postfix(FoodStorage __instance)
            {

                foreach (GameObject gameObject in __instance.storage.items)  // 先移除
                {
                    ApplyStoredItemModifiers.Invoke(__instance.storage, new object[] { gameObject, false, true });
                }

                _defaultStoredItemModifers.SetValue(__instance.storage, InitStoredItemModifers);
                foreach (GameObject gameObject in __instance.storage.items)
                {
                    ApplyStoredItemModifiers.Invoke(__instance.storage, new object[] { gameObject, true, true });
                }
                return true;
            }
            private static readonly FieldInfo _defaultStoredItemModifers = typeof(Storage).GetField("defaultStoredItemModifers", BindingFlags.Instance | BindingFlags.NonPublic);
            private static List<Storage.StoredItemModifier> InitStoredItemModifers = new List<Storage.StoredItemModifier> { Storage.StoredItemModifier.Hide };
            private static readonly MethodInfo ApplyStoredItemModifiers = typeof(Storage).GetMethod("ApplyStoredItemModifiers", BindingFlags.Instance | BindingFlags.NonPublic);

        }
    }
}
