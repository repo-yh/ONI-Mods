using KSerialization;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Unlock_Cheat.Harvest
{
    [SerializationConfig(MemberSerialization.OptIn)]
    public class SolidConduitDispenser_Patch2 : SolidConduitDispenser
    {
        public override void OnSpawn()
        {
            base.OnSpawn();
        }
    }
}
