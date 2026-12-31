using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using Unlock_Cheat.Harvest;

namespace Unlock_Cheat.RocketPatch
{
    internal class Rocket_RailGun
    {
        [HarmonyPatch(typeof(RailGun))]
        [HarmonyPatch("MaxLaunchMass", MethodType.Getter)]
        public class RailGun_MaxLaunchMass
        {
            public static void Postfix(ref float __result)
            {
                __result = 20000f;
            }
        }

        [HarmonyPatch(typeof(RailGunConfig))]
        [HarmonyPatch("DoPostConfigureComplete")]
        public class RailGunConfig_DoPostConfigureComplete
        {
            public static void Postfix(GameObject go)
            {
                go.GetComponent<Storage>().capacityKg = 20000f;
            }
        }

        [HarmonyPatch(typeof(RailGunPayloadConfig))]
        [HarmonyPatch("CreatePrefab")]
        public class RailGunPayloadConfig_CreatePrefab
        {
            public static void Postfix(GameObject __result)
            {
                __result.GetComponent<Storage>().capacityKg = 200000f;
            }
        }
    }

    internal class Rocket_RailGunOpener
    {
        private static readonly Dictionary<RailGunPayloadOpener, SolidConduitDispenser_Patch> __dispensers = new Dictionary<RailGunPayloadOpener, SolidConduitDispenser_Patch>();

        [HarmonyPatch(typeof(RailGunPayloadOpener))]
        [HarmonyPatch("OnSpawn")]
        public class RailGunPayloadOpener_OnSpawn
        {
            public static void Postfix(RailGunPayloadOpener __instance)
            {
                __instance.gameObject.UpdateComponentRequirement<SolidConduitDispenser>(false);
                SolidConduitDispenser_Patch dispenser = __instance.gameObject.AddComponent<SolidConduitDispenser_Patch>();
                dispenser.storage = __instance.resourceStorage;
                dispenser.alwaysDispense = true;
                dispenser.useSecondaryOutput = true;
                dispenser.solidOnly = true;
                __dispensers[__instance] = dispenser;
            }
        }

        [HarmonyPatch(typeof(RailGunPayloadOpener))]
        [HarmonyPatch("OnCleanUp")]
        public class RailGunPayloadOpener_OnCleanUp
        {
            public static bool Prefix(RailGunPayloadOpener __instance, int ___liquidOutputCell, FlowUtilityNetwork.NetworkItem ___liquidNetworkItem, int ___gasOutputCell, FlowUtilityNetwork.NetworkItem ___gasNetworkItem, int ___solidOutputCell)
            {
                Conduit.GetNetworkManager(__instance.liquidPortInfo.conduitType).RemoveFromNetworks(___liquidOutputCell, ___liquidNetworkItem, is_endpoint: true);
                Conduit.GetNetworkManager(__instance.gasPortInfo.conduitType).RemoveFromNetworks(___gasOutputCell, ___gasNetworkItem, is_endpoint: true);
                object solidDispenser = null;
                if (!__dispensers.TryGetValue(__instance, out SolidConduitDispenser_Patch dispenser))
                {
                    Debug.Log(" === RailGunPayloadOpener_OnCleanUp not find SolidConduitDispenser_Patch === ");
                }
                else
                {
                    solidDispenser = dispenser;
                    __dispensers.Remove(__instance);
                }
                Game.Instance.solidConduitSystem.RemoveFromNetworks(___solidOutputCell, solidDispenser, is_endpoint: true);
                return false;
            }
        }
    }
}
