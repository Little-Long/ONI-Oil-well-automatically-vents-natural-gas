using HarmonyLib;
using PeterHan.PLib.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TUNING;
using UnityEngine;
using static STRINGS.BUILDINGS.PREFABS;

namespace 油井自动排放天然气精炼器无天然气
{
    public class 油井自动排放天然气精炼器无天然气
    {
        // ***********************************************************************
        [HarmonyPatch(typeof(OilWellCap), "AddGasPressure")]
        public class OilWellCap_dePressure
        {
            // Token: 0x06000004 RID: 4 RVA: 0x0000216C File Offset: 0x0000036C
            public static void Postfix(OilWellCap __instance)
            {
                // 获取压力状态实例
                OilWellCap.StatesInstance value = Traverse.Create(__instance).Field("smi").GetValue<OilWellCap.StatesInstance>();

                // 获取当前压力百分比
                bool flag = value.GetPressurePercent() > 0.1f;

                //bool flag = Traverse.Create(__instance).Field("smi").GetValue<OilWellCap.StatesInstance>()
                    //.GetPressurePercent() > 0.01f;
                bool flag2 = flag;
                if (flag2)
                {
                    __instance.ReleaseGasPressure(50f);
                }
            }
        }
        //***********************************************************************
        [HarmonyPatch(typeof(OilRefineryConfig), "ConfigureBuildingTemplate")]
        public class OilRefine_none_nature_gas
        {
            public static void Postfix(GameObject go, Tag prefab_tag)
            {
                //输出10kg石油和不输出天然气
                go.AddOrGet<ElementConverter>().outputElements = new ElementConverter.OutputElement[]
                {
                    new ElementConverter.OutputElement(SingletonOptions<TestModSettings>.Instance.a1, SimHashes.Petroleum, 348.15f, false, true, 0f, 1f, 1f, byte.MaxValue, 0, true),
                    new ElementConverter.OutputElement(SingletonOptions<TestModSettings>.Instance.a2, SimHashes.Methane, 348.15f, false, false, 0f, 3f, 1f, byte.MaxValue, 0, true)
                };
                //过压为20kg
                go.AddOrGet<OilRefinery>().overpressureMass = 20f;
            }
        }
    }
}
