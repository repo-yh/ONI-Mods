using System;
using Newtonsoft.Json;
using PeterHan.PLib.Options;
using KMod;
using Klei;
using System.Linq;
using System.Collections.Generic;

namespace Unlock_Cheat
{

    [JsonObject(MemberSerialization.OptIn)]
    [ModInfo("", null, false)]
    [ConfigFile("config.json", true, true)]
    [RestartRequired]
    internal sealed class Options : SingletonOptions<Options>
    {

        [JsonProperty]
        [Option("成就解锁", "debug 沙盒能解锁成就.", null)]
        public bool Achievement { get; set; }

        [JsonProperty]
        [Option("皮肤解锁", "解锁全皮肤!!!请勿宣传!!!", null)]
        public bool Skin { get; set; }

        [JsonProperty]
        [Option("管道相变", "禁止气液管道内容物相变.", null)]
        public bool Conduit { get; set; }

        [JsonProperty]
        [Option("自动前往诊疗床", "复制人受伤害后自动前往医疗床.", null)]
        public bool AutoGoToMedBed { get; set; } = true;

        [JsonProperty]
        [Option("物质挥发", "禁止物质挥发(除氧石).", "禁止物质挥发")]
        public bool Nosublimate { get; set; }

        [JsonProperty]
        [Option("电路过载", "取消电路过载损害.", null)]
        public bool CircuitOverloaded { get; set; }

        [JsonProperty]
        [Option("存储箱内容物隔离", "建筑内部存储箱不与外界温度交换", null)]
        public bool Storage_Patch { get; set; } = true;

        [JsonProperty]
        [Option("擦拭", "擦拭无视液体质量", null)]
        public bool MopTool { get; set; }

        [JsonProperty]
        [Option("辐射粒子移动衰减", "取消辐射粒子移动衰减", null)]
        [RequireDLCAttribute(DlcManager.EXPANSION1_ID)]
        public bool HighEnergyParticle { get; set; }

        [JsonProperty]
        [Option("植物变异", "种子/植物添加变异按钮.", "植物变异")]
        [RequireDLCAttribute(DlcManager.EXPANSION1_ID)]

        public bool MutantPlant { get; set; }

        [JsonProperty]
        [Option("允许植物多次变异", "变异植物添加也变异按钮,选择好需要的变异后.重新保存读档只有最后一次变异才会生效.否则面板上的数据不准确,实际上是多个变异效果叠加,会有意料之外的效果", "植物变异")]
        [RequireDLCAttribute(DlcManager.EXPANSION1_ID)]

        public bool MutantPlant_Mult { get; set; }

        [JsonProperty]
        [Option("变异植物自动收获", "所有的变异植物都会自动收获按,需要开启植物变异", "植物变异")]
        [RequireDLCAttribute(DlcManager.EXPANSION1_ID)]

        public bool MutantPlant_SelfHarvest { get; set; }

        [JsonProperty]
        [Option("太空挖矿倍率(游戏默认1)", "用更少的钻石挖更多的矿", "太空挖矿")]
        [Limit(1f,1000f)]
        [RequireDLCAttribute(DlcManager.EXPANSION1_ID)]

        public float Harvest_mult { get; set; } = 1f;

        [JsonProperty]
        [Option("火箭货仓容量修改(游戏默认1)", "挖矿效率提高应该搭配更大的货仓,装卸端口也会同步提高", "太空挖矿")]
        [Limit(1f, 1000f)]
        [RequireDLCAttribute(DlcManager.EXPANSION1_ID)]

        public float Harvest_storage_mult { get; set; } = 1f;

        [JsonProperty]
        [Option("火箭端口固体卸载器修改", "装卸器轨道绿口应该以单个物质总质量输出，而不是20kg分片，否则会很长一段时间都在卸载货物", "太空挖矿")]
        [RequireDLCAttribute(DlcManager.EXPANSION1_ID)]
        public bool Harvest_SolidConduitDispenser_Patched { get; set; }

        [JsonProperty]
        [Option("太空矿物质量修改(游戏默认1)", "挖矿效率提高应该搭配更大的矿物POI", "太空挖矿")]
        [Limit(1f, 1000f)]
        [RequireDLCAttribute(DlcManager.EXPANSION1_ID)]

        public float Harvest_poi_mult { get; set; } = 1f;

        [JsonProperty]
        [Option("伤害修改", "单发火箭伤害", "宇宙内爆破弹")]
        [Limit(0, 1000)]
        [RequireDLCAttribute(DlcManager.EXPANSION1_ID)]
        [RequireDLCAttribute(DlcManager.DLC4_ID)]
        public int MissileLongRange_damage { get; set; } = 10;


        [JsonProperty]
        [Option("基础辐射药丸", "基础辐射药丸施用的最低辐射值(游戏默认0)", null)]
        [Limit(0, 100)]
        [RequireDLCAttribute(DlcManager.EXPANSION1_ID)]
        public float BasicRadPill_MinRAD { get; set; } = 0f;

        [JsonProperty]
        [Option("存储箱内蛋失活速度", "活性减少100%的总秒数(游戏默认6000)", null)]
        [Limit(1f, 6000f)]
        public float EggSuppressedTime { get; set; } = 6000f;


        [JsonProperty]
        [Option("启用", "启用火箭修改器", "火箭")]
        [RequireDLCAttribute(DlcManager.EXPANSION1_ID)]
        public bool Rocket_Enable { get; set; } = false;
        [JsonProperty]
        [Option("火箭舱墙壁可拆除", "火箭舱墙壁可以被拆除", "火箭")]
        [RequireDLCAttribute(DlcManager.EXPANSION1_ID)]
        public bool RocketTile_Deconstruction { get; set; } = false;

        [JsonProperty]
        [Option("火箭移动速度", "调整火箭移动速度倍率", "火箭")]
        [RequireDLCAttribute(DlcManager.EXPANSION1_ID)]
        [Limit(1, 10)]

        public float Rocket_Speed { get; set; } = 1f;

        [JsonProperty]
        [Option("菌泥", "", "禁止物质挥发")]
        public bool SlimeMold { get; set; } = true;

        [JsonProperty]
        [Option("污染水", "", "禁止物质挥发")]
        public bool DirtyWater { get; set; } = true;

        [JsonProperty]
        [Option("污染土", "", "禁止物质挥发")]
        public bool ToxicSand { get; set; } = true;

        [JsonProperty]
        [Option("污染泥", "", "禁止物质挥发")]
        public bool ToxicMud { get; set; } = true;

        [JsonProperty]
        [Option("漂白石", "", "禁止物质挥发")]
        public bool BleachStone { get; set; } = true;

        private static readonly Dictionary<string, SimHashes> Sublimates_ElementMappings = new Dictionary<string, SimHashes>
    {
        [nameof(SlimeMold)] = SimHashes.SlimeMold,
        [nameof(DirtyWater)] =  SimHashes.DirtyWater,
        [nameof(ToxicSand)]=  SimHashes.ToxicSand,
        [nameof(ToxicMud)] = SimHashes.ToxicMud,
        [nameof(BleachStone)] = SimHashes.BleachStone
    };
        public Options()
        {
            this.Achievement = true;
            this.Skin = false;
            this.Conduit = true;
            this.Nosublimate = true;
            this.CircuitOverloaded = false;
            this.MutantPlant = true;
            this.MutantPlant_Mult = false;
            this.MutantPlant_SelfHarvest= false;
            this.Harvest_SolidConduitDispenser_Patched = false;
            this.HighEnergyParticle = false;
            this.MopTool = true;

        }

        public List<SimHashes> GetSublimates()
        {
            return Sublimates_ElementMappings
               .Where(kv => (bool)this.GetType().GetProperty(kv.Key)?.GetValue(this))
               .Select(kv => kv.Value)
               .ToList(); ;
        }
    }
}
