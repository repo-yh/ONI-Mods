using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using laz_yh.Commons;

namespace Unlock_Cheat
{
    public static class Unlock_Cheat
    {

        public static UserMod2 UnlockCheat { get; set; }
        internal static Options Options = SingletonOptions<Options>.Instance;

        public class Load : UserMod2
        {

            Dictionary<string, string> translations;
            private const string SuppressNotifications = "1832319118";

            public override void OnLoad(Harmony harmony)
            {

                UnlockCheat = this;
                ManualPatch.ManualPatch_init(harmony, this.assembly.GetTypes());
                PUtil.InitLibrary(false);
                new POptions().RegisterOptions(this, typeof(Options));
#if DEBUG
                ModUtil.RegisterForTranslation(typeof(Languages));
#else
            Localization.RegisterForTranslation(typeof(Languages));
#endif

                Commons.Translation_Patch.TryLoadTranslations(this, out translations);

                if (Options.Achievement) ManualPatch.ManualPatch_NS("Unlock_Cheat.AchievementUnlock");
                if (Options.Skin) ManualPatch.ManualPatch_NS("Unlock_Cheat.ItemSkinUnlock");
                if (Options.Conduit) ManualPatch.ManualPatch_NS("Unlock_Cheat.Conduit_mod");
                if (Options.Nosublimate) ManualPatch.ManualPatch_NS("Unlock_Cheat.Nosublimate");
                if (Options.CircuitOverloaded) ManualPatch.ManualPatch_NS("Unlock_Cheat.CircuitOverloaded");
                if (Options.MopTool) ManualPatch.ManualPatch_NS("Unlock_Cheat.MopTool_Patch");
                if(Options.AutoGoToMedBed) ManualPatch.ManualPatch_NS("Unlock_Cheat.AutoGoToMedBed");
                if(Options.Storage_Patch) ManualPatch.ManualPatch_NS("Storage_Isolation");

                if (DlcManager.IsExpansion1Active()) {
                    if (Options.MutantPlant) ManualPatch.ManualPatch_NS("Unlock_Cheat.MutantPlants");
                    if (Options.MutantPlant && Options.MutantPlant_SelfHarvest) ManualPatch.ManualPatch_NS("Unlock_Cheat.MutantPlants.SelfHarvestPatch");
                    if (DlcManager.IsContentSubscribed("DLC4_ID")) ManualPatch.ManualPatch_NS("Unlock_Cheat.MissileLongRange");
                    if (Options.HighEnergyParticle) ManualPatch.ManualPatch_NS("Unlock_Cheat.HighEnergyParticle_Patch");
                    if (Options.Rocket_Enable) ManualPatch.ManualPatch_NS("Unlock_Cheat.RocketPatch");
                    ManualPatch.ManualPatch_NS("Unlock_Cheat.BasicRadPill");
                    ManualPatch.ManualPatch_NS("Unlock_Cheat.Harvest");
                    ManualPatch.ManualPatch_NS("NuclearResearch");

                }
                // 默认 6000 秒即原版速率，无需附加修正效果，也不打 patch
                if (Options.EggSuppressedTime != 6000f)
                {
                    ManualPatch.ManualPatch_NS("Unlock_Cheat.IncubationMonitorPatch");
                }


            }

            public override void OnAllModsLoaded(Harmony harmony, IReadOnlyList<Mod> mods)
            {

                if (SingletonOptions<Options>.Instance.MutantPlant && !ModUtils.HasModbydlc(mods, new List<string>() { SuppressNotifications }))
                {
                    ManualPatch.ManualPatch_NS("Unlock_Cheat.MutantPlants.CopySettingPatch");
                    Debug.Log("[Unlock_Cheat] 植物复制按钮启用");
                }
                else
                {
                    Debug.LogFormat("[Unlock_Cheat] 植物复制按钮被mod_steamid: {0} 启用", SuppressNotifications);
                }
                foreach (MethodBase method in harmony.GetPatchedMethods())
                {
                    Debug.LogFormat("[Unlock_Cheat] 修补了：{0}.{1}", method.DeclaringType.FullName, method.Name);
                }
                Debug.Log("---> ForceFirstLoad translate ");
                try
                {
                    Localization.Initialize();
                }
                catch (Exception _)
                {
                    
                    //Debug.LogWarning(obj);
                }

            }

        }

    }
}
