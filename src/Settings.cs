using UnityModManagerNet;
using UnityEngine;

namespace BpmDisplay
{
    /// <summary>文字在锚点处的水平对齐方式。</summary>
    public enum TextAlignMode
    {
        左对齐 = 0,
        居中 = 1,
        右对齐 = 2
    }

    /// <summary>
    /// UMM 设置面板中可调整的全部选项（自动生成 UI 并保存到 Settings.xml）。
    /// </summary>
    public class Settings : UnityModManager.ModSettings, IDrawable
    {
        [Draw("显示「方块 BPM」")]
        public bool ShowTileBpm = true;

        [Draw("显示「实际 BPM」")]
        public bool ShowActualBpm = true;

        [Draw("字号（按 1920×1080 参考分辨率缩放）", DrawType.Slider, Min = 12, Max = 120, Precision = 0)]
        public int FontSize = 32;

        [Draw("水平位置 X（0 = 最左，1 = 最右）", DrawType.Slider, Min = 0.0, Max = 1.0, Precision = 3)]
        public float PosX = 0.98f;

        [Draw("垂直位置 Y（0 = 最上，1 = 最下）", DrawType.Slider, Min = 0.0, Max = 1.0, Precision = 3)]
        public float PosY = 0.96f;

        [Draw("对齐方式")]
        public TextAlignMode Align = TextAlignMode.右对齐;

        [Draw("小数位数", DrawType.Slider, Min = 0, Max = 3, Precision = 0)]
        public int Decimals = 0;

        [Draw("文字颜色")]
        public Color TextColor = Color.white;

        [Draw("文字阴影")]
        public bool UseShadow = true;

        [Draw("文字加粗")]
        public bool Bold = false;

        public void OnChange()
        {
            // HUD 每帧读取 Settings，无需额外处理
        }

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }
    }
}
