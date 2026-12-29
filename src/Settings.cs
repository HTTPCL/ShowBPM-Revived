using System;
using System.Globalization;
using UnityModManagerNet;
using UnityEngine;

namespace ShowBPMRevived
{
    /// <summary>文字在锚点处的水平对齐方式。</summary>
    public enum TextAlignMode
    {
        左对齐 = 0,
        居中 = 1,
        右对齐 = 2
    }

    /// <summary>文字颜色显示模式。</summary>
    public enum ColorDisplayMode
    {
        纯色 = 0,
        双色渐变 = 1,
        渐进变色 = 2,
        双色渐变加渐进变色 = 3
    }

    /// <summary>双色渐变方向。</summary>
    public enum GradientDirectionMode
    {
        水平从左到右 = 0,
        垂直从上到下 = 1
    }

    /// <summary>
    /// UMM 设置面板中可调整的全部选项（自动生成 UI 并保存到 Settings.xml）。
    /// </summary>
    public class Settings : UnityModManager.ModSettings, IDrawable
    {
        [Draw("显示「方块 BPM」")]
        public bool ShowTileBpm = true;

        [Draw("方块 BPM 自定义文字", DrawType.Field, Width = 260, Tooltip = "{value} 会替换为 BPM 数值；不写 {value} 时数值追加在文字后面")]
        public string TileTextTemplate = "方块 BPM：{value}";

        [Draw("显示「实际 BPM」")]
        public bool ShowActualBpm = true;

        [Draw("实际 BPM 自定义文字", DrawType.Field, Width = 260, Tooltip = "{value} 会替换为 BPM 数值；不写 {value} 时数值追加在文字后面")]
        public string ActualTextTemplate = "实际 BPM：{value}";

        [Draw("字号（按 1920×1080 参考分辨率缩放）", DrawType.Slider, Min = 12, Max = 120, Precision = 0)]
        public int FontSize = 32;

        // X / Y 位置由自定义控件绘制（滑动条 + 可直接输入的数值框），仍保存在 Settings.xml 中
        public float PosX = 0.98f;
        public float PosY = 0.96f;

        [Draw(DrawType.CustomGUI)]
        private Action<Settings> _positionDrawer;

        [Draw("对齐方式")]
        public TextAlignMode Align = TextAlignMode.右对齐;

        [Draw("小数位数", DrawType.Slider, Min = 0, Max = 3, Precision = 0)]
        public int Decimals = 0;

        [Draw("颜色模式", Tooltip = "纯色：只使用主颜色；双色渐变：主颜色到次颜色渐变；渐进变色：主颜色色相随时间循环；双色渐变加渐进变色：渐变同时色相循环")]
        public ColorDisplayMode ColorMode = ColorDisplayMode.纯色;

        [Draw("文字主颜色")]
        public Color TextColor = Color.white;

        [Draw("文字次颜色（渐变终点色）")]
        public Color SecondaryColor = new Color(0.45f, 0.85f, 1f, 1f);

        [Draw("渐变方向")]
        public GradientDirectionMode GradientDirection = GradientDirectionMode.水平从左到右;

        [Draw("渐进变色速度（每秒循环圈数）", DrawType.Slider, Min = 0.02, Max = 2.0, Precision = 2)]
        public float ColorCycleSpeed = 0.25f;

        [Draw("文字阴影")]
        public bool UseShadow = true;

        [Draw("文字加粗")]
        public bool Bold = false;

        // 以下输入缓冲仅用于位置输入框编辑，不参与 XML 序列化
        private string _posXInput;
        private string _posYInput;
        private bool _posXEditing;
        private bool _posYEditing;

        public Settings()
        {
            _positionDrawer = DrawPositionControls;
        }

        private void DrawPositionControls(Settings self)
        {
            DrawSliderWithInput("水平位置 X（0=最左，1=最右）", ref self.PosX, ref self._posXInput, ref self._posXEditing, "ShowBPMRevived_PosX", 0f, 1f);
            DrawSliderWithInput("垂直位置 Y（0=最上，1=最下）", ref self.PosY, ref self._posYInput, ref self._posYEditing, "ShowBPMRevived_PosY", 0f, 1f);
        }

        private static void DrawSliderWithInput(string label, ref float value, ref string input, ref bool editing, string controlName, float min, float max)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, GUILayout.ExpandWidth(false));
            GUILayout.Space(5f);

            float sliderValue = GUILayout.HorizontalSlider(value, min, max, GUILayout.Width(200f));
            if (Mathf.Abs(sliderValue - value) > 1e-6f)
            {
                value = Mathf.Clamp(RoundTo3(sliderValue), min, max);
                if (editing)
                {
                    GUI.FocusControl(null);
                    editing = false;
                }
                input = null;
            }

            GUILayout.Space(5f);

            bool focused = GUI.GetNameOfFocusedControl() == controlName;
            if (focused)
            {
                if (!editing || input == null)
                {
                    input = Format3(value);
                }
                editing = true;
            }
            else
            {
                editing = false;
                input = null;
            }

            string shown = focused ? input : Format3(value);
            GUI.SetNextControlName(controlName);
            string edited = GUILayout.TextField(shown, GUILayout.Width(64f));

            if (focused)
            {
                if (edited != input)
                {
                    input = edited;
                    if (TryParseNumber(edited, out float parsed))
                    {
                        value = Mathf.Clamp(RoundTo3(parsed), min, max);
                    }
                }

                if (Event.current.type == EventType.KeyDown &&
                    (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter))
                {
                    GUI.FocusControl(null);
                    editing = false;
                    input = null;
                    Event.current.Use();
                }
            }

            GUILayout.EndHorizontal();
        }

        private static float RoundTo3(float v)
        {
            return Mathf.Round(v * 1000f) / 1000f;
        }

        private static string Format3(float v)
        {
            return v.ToString("F3", CultureInfo.InvariantCulture);
        }

        private static bool TryParseNumber(string text, out float result)
        {
            result = 0f;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            string s = text.Trim().Replace(',', '.');
            if (!float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
            {
                return false;
            }

            return !float.IsNaN(result) && !float.IsInfinity(result);
        }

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
