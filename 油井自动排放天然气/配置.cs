using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace 油井自动排放天然气精炼器无天然气
{
    [RestartRequired]
    [JsonObject(MemberSerialization.OptIn)]
    [ConfigFile("Controler.json", true, false)]
    [ModInfo("https://github.com/nlyd2496/ONI-Mods", "mmm.png", true)]
    public class TestModSettings
	{
        //--------------------------------------------------------------------------------------------
        [Option("石油产出质量（kg）", "Quality of oil output (kg)", null, Format = "F0")]
		[Limit(1.0, 10.0)]
		[JsonProperty]
		public float a1 { get; set; } = 10f;//默认数值
        //--------------------------------------------------------------------------------------------
        [Option("天然气质量", "Quality of nature gas", null, Format = "F0")]
        [Limit(0.0, 10.0)]
        [JsonProperty]
        public float a2 { get; set; } = 0f;
        //--------------------------------------------------------------------------------------------
    }
}	

