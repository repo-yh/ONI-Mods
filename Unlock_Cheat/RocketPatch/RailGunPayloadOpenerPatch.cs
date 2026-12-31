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
        [HarmonyPatch(typeof(RailGunPayloadOpener))]
        [HarmonyPatch("OnSpawn")]
        public class RailGunPayloadOpener_OnSpawn
        {
            public static void Postfix(RailGunPayloadOpener __instance, ref SolidConduitDispenser __solidDispenser)
            {
                __instance.gameObject.UpdateComponentRequirement<SolidConduitDispenser>(false);
                SolidConduitDispenser_Patch2 dispenser = __instance.gameObject.AddComponent<SolidConduitDispenser_Patch2>();
                dispenser.storage = __instance.resourceStorage;
                dispenser.alwaysDispense = true;
                dispenser.useSecondaryOutput = true;
                dispenser.solidOnly = true;
                __solidDispenser = dispenser;
            }
        }
    }
}
