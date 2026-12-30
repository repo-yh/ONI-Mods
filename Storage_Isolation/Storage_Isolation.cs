using HarmonyLib;
using KMod;
using KSerialization;
using System.Collections.Generic;
using UnityEngine;

namespace Storage_Isolation
{
    public class Storage_Patch
    {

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
                    if (__instance.GetComponent<BuildingComplete>() != null)
                    {
                        StorageIsolationToggle toggle = __instance.gameObject.AddOrGet<StorageIsolationToggle>();
                        if (toggle.originalModifiers == null)
                        {
                            toggle.originalModifiers = new List<Storage.StoredItemModifier>(___defaultStoredItemModifers);
                        }
                    }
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

        internal static readonly Storage.StoredItemModifier[] AllModifiers =
        {
            Storage.StoredItemModifier.Hide,
            Storage.StoredItemModifier.Seal,
            Storage.StoredItemModifier.Insulate,
            Storage.StoredItemModifier.Preserve
        };

        internal static void ApplyModifier(GameObject item, Storage.StoredItemModifier modifier, bool isStored)
        {
            switch (modifier)
            {
                case Storage.StoredItemModifier.Hide:
                    Storage.MakeItemInvisible(item, isStored, false);
                    break;
                case Storage.StoredItemModifier.Seal:
                    Storage.MakeItemSealed(item, isStored, false);
                    break;
                case Storage.StoredItemModifier.Insulate:
                    Storage.MakeItemTemperatureInsulated(item, isStored, false);
                    break;
                case Storage.StoredItemModifier.Preserve:
                    Storage.MakeItemPreserved(item, isStored, false);
                    break;
            }
        }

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

    [SerializationConfig(MemberSerialization.OptIn)]
    public class StorageIsolationToggle : KMonoBehaviour, ISaveLoadable
    {
        [Serialize]
        private bool isolated = true;

        [SerializeField]
        internal List<Storage.StoredItemModifier> originalModifiers;

        private int refreshUserMenuHandle = -1;

        private int copySettingsHandle = -1;

        private Storage storage;

        private static readonly System.Action<object, object> OnRefreshUserMenuDelegate = delegate(object component, object data)
        {
            ((StorageIsolationToggle)component).OnRefreshUserMenu(data);
        };

        private static readonly System.Action<object, object> OnCopySettingsDelegate = delegate(object component, object data)
        {
            ((StorageIsolationToggle)component).OnCopySettings(data);
        };

        protected override void OnSpawn()
        {
            base.OnSpawn();
            storage = GetComponent<Storage>();
            refreshUserMenuHandle = Subscribe(493375141, OnRefreshUserMenuDelegate, this);
            copySettingsHandle = Subscribe(-905833192, OnCopySettingsDelegate, this);
        }

        protected override void OnCleanUp()
        {
            Unsubscribe(ref refreshUserMenuHandle);
            Unsubscribe(ref copySettingsHandle);
            base.OnCleanUp();
        }

        private void OnRefreshUserMenu(object data)
        {
            KIconButtonMenu.ButtonInfo button = isolated
                ? new KIconButtonMenu.ButtonInfo("action_switch_toggle", "取消存储隔离", Toggle, Action.NumActions, null, null, null, "关闭该建筑的存储隔离，恢复原版修饰符")
                : new KIconButtonMenu.ButtonInfo("action_switch_toggle", "开启存储隔离", Toggle, Action.NumActions, null, null, null, "开启该建筑的存储隔离");
            Game.Instance.userMenu.AddButton(base.gameObject, button);
        }

        private void OnCopySettings(object data)
        {
            if (!(data is GameObject source)) return;
            StorageIsolationToggle sourceToggle = source.GetComponent<StorageIsolationToggle>();
            if (sourceToggle == null) return;
            if (sourceToggle.isolated == isolated) return;
            Toggle();
        }

        private void Toggle()
        {
            if (storage == null) return;
            List<Storage.StoredItemModifier> current = isolated
                ? Storage_Patch.defaultStoredItemModifiers
                : originalModifiers;
            List<Storage.StoredItemModifier> target = isolated
                ? originalModifiers
                : Storage_Patch.defaultStoredItemModifiers;

            List<Storage.StoredItemModifier> toRemove = new List<Storage.StoredItemModifier>();
            List<Storage.StoredItemModifier> toApply = new List<Storage.StoredItemModifier>();
            for (int i = 0; i < Storage_Patch.AllModifiers.Length; i++)
            {
                Storage.StoredItemModifier m = Storage_Patch.AllModifiers[i];
                bool inOld = current.Contains(m);
                bool inNew = target.Contains(m);
                if (inOld && !inNew) toRemove.Add(m);
                else if (!inOld && inNew) toApply.Add(m);
            }

            SetModifiers(storage, target);
            foreach (GameObject item in storage.items)
            {
                if (item == null) continue;
                foreach (Storage.StoredItemModifier m in toRemove)
                    Storage_Patch.ApplyModifier(item, m, false);
                foreach (Storage.StoredItemModifier m in toApply)
                    Storage_Patch.ApplyModifier(item, m, true);
            }

            isolated = !isolated;
            Game.Instance.userMenu.Refresh(base.gameObject);
        }

        private static void SetModifiers(Storage storage, List<Storage.StoredItemModifier> modifiers)
        {
            storage.SetDefaultStoredItemModifiers(modifiers);
        }
    }
}
