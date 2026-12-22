using System;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace BpmDisplay
{
    /// <summary>
    /// 屏幕上的 BPM 文本 HUD。由 Main.OnToggle 创建并挂到常驻 GameObject 上。
    /// </summary>
    public class BpmHud : MonoBehaviour
    {
        private const float ReferenceWidth = 1920f;
        private const float ReferenceHeight = 1080f;

        private Text _text;
        private Shadow _shadow;
        private RectTransform _textRect;
        private Font _fallbackFont;

        // 缓存上一次应用的设置，只在变化时写入 UI 组件
        private int _appliedFontSize = -1;
        private bool _appliedBold;
        private bool _appliedShadow;
        private Color _appliedColor = new Color(-1f, -1f, -1f, -1f);
        private float _appliedPosX = float.NaN;
        private float _appliedPosY = float.NaN;
        private TextAlignMode _appliedAlign = (TextAlignMode)(-1);
        private Font _appliedFont;
        private string _appliedText;
        private bool _textDirty = true;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);

            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10001;

            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var textGo = new GameObject("BpmText", typeof(RectTransform));
            textGo.transform.SetParent(transform, false);

            _textRect = textGo.GetComponent<RectTransform>();
            _text = textGo.AddComponent<Text>();
            _text.alignment = TextAnchor.UpperRight;
            _text.horizontalOverflow = HorizontalWrapMode.Overflow;
            _text.verticalOverflow = VerticalWrapMode.Overflow;
            _text.raycastTarget = false;
            _text.supportRichText = false;

            _shadow = textGo.AddComponent<Shadow>();
            _shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            _shadow.effectDistance = new Vector2(2f, -2f);

            _text.gameObject.SetActive(false);
        }

        private void Update()
        {
            var settings = Main.Settings;
            if (settings == null || _text == null)
            {
                return;
            }

            bool visible = ShouldShow() && (settings.ShowTileBpm || settings.ShowActualBpm);
            if (_text.gameObject.activeSelf != visible)
            {
                _text.gameObject.SetActive(visible);
            }
            if (!visible)
            {
                return;
            }

            RefreshFont();
            ApplyStyle(settings);
            ApplyLayout(settings);

            if (TryGetBpm(out double tileBpm, out double actualBpm))
            {
                string content = BuildText(settings, tileBpm, actualBpm);
                if (content != _appliedText)
                {
                    _appliedText = content;
                    _text.text = content;
                    _textDirty = true;
                }
            }

            if (_textDirty)
            {
                _textDirty = false;
                ResizeToPreferred();
            }
        }

        private static bool ShouldShow()
        {
            var controller = ADOBase.controller;
            if (controller == null || controller.paused || !controller.gameworld)
            {
                return false;
            }

            var conductor = ADOBase.conductor;
            if (conductor == null || conductor.song == null || conductor.bpm <= 0f)
            {
                return false;
            }

            var lm = ADOBase.lm;
            if (lm == null || lm.listFloors == null || lm.listFloors.Count == 0)
            {
                return false;
            }

            var ui = ADOBase.uiController;
            if (ui != null && ui.isWipingToBlack)
            {
                return false;
            }

            string scene = ADOBase.sceneName;
            if (string.IsNullOrEmpty(scene) || scene == "scnSplash" || scene == "scnLoading" || scene == "scnCalibration")
            {
                return false;
            }

            return true;
        }

        private static bool TryGetBpm(out double tileBpm, out double actualBpm)
        {
            tileBpm = 0.0;
            actualBpm = 0.0;

            try
            {
                var conductor = ADOBase.conductor;
                var controller = ADOBase.controller;
                if (conductor == null || controller == null)
                {
                    return false;
                }

                float baseBpm = conductor.bpm;
                if (baseBpm <= 0f)
                {
                    return false;
                }

                // 音高倍率：包含谱面 pitch 设置、速度试炼倍率、编辑器播放速度
                float pitch = 1f;
                if (conductor.song != null && conductor.song.pitch > 0f)
                {
                    pitch = conductor.song.pitch;
                }

                scrFloor floor = controller.currFloor;
                if (floor == null)
                {
                    return false;
                }

                double speed = floor.speed > 0f ? floor.speed : 1.0;

                // 方块 BPM = 谱面基础 BPM × 音高倍率 × 当前方块速度倍率
                tileBpm = baseBpm * (double)pitch * speed;

                // 实际 BPM = 60 / 当前方块到下一方块的真实时间间隔
                // entryTime 为谱面时间（未乘音高），除以 pitch 才是真实时间
                scrFloor next = floor.nextfloor;
                if (next != null)
                {
                    double delta = next.entryTime - floor.entryTime;
                    if (delta > 1e-9)
                    {
                        actualBpm = 60.0 * pitch / delta;
                    }
                    else
                    {
                        actualBpm = tileBpm;
                    }
                }
                else
                {
                    actualBpm = tileBpm;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string BuildText(Settings settings, double tileBpm, double actualBpm)
        {
            var sb = new StringBuilder();
            if (settings.ShowTileBpm)
            {
                sb.Append("方块 BPM：").Append(FormatBpm(tileBpm, settings.Decimals));
            }
            if (settings.ShowActualBpm)
            {
                if (sb.Length > 0)
                {
                    sb.Append('\n');
                }
                sb.Append("实际 BPM：").Append(FormatBpm(actualBpm, settings.Decimals));
            }
            return sb.ToString();
        }

        private static string FormatBpm(double value, int decimals)
        {
            if (decimals < 0)
            {
                decimals = 0;
            }
            else if (decimals > 3)
            {
                decimals = 3;
            }

            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                value = 0.0;
            }
            if (Math.Abs(value) < 5e-7)
            {
                value = 0.0;
            }

            return value.ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        }

        private void RefreshFont()
        {
            Font font = null;

            try
            {
                var gc = RDConstants.data;
                if (gc != null)
                {
                    // 固定使用中文字体，保证游戏语言为英文时中文标签也能正常显示
                    font = gc.chineseFont;
                }
            }
            catch
            {
            }

            if (font == null)
            {
                try
                {
                    RDString.Setup();
                    font = RDString.fontData.font;
                }
                catch
                {
                }
            }

            if (font == null)
            {
                if (_fallbackFont == null)
                {
                    _fallbackFont = Font.CreateDynamicFontFromOSFont(
                        new[] { "Microsoft YaHei", "SimHei", "PingFang SC", "Arial" }, 32);
                }
                font = _fallbackFont;
            }

            if (font != null && _appliedFont != font)
            {
                _appliedFont = font;
                _text.font = font;
                _textDirty = true;
            }
        }

        private void ApplyStyle(Settings settings)
        {
            int fontSize = Mathf.Clamp(settings.FontSize, 1, 300);
            if (_appliedFontSize != fontSize)
            {
                _appliedFontSize = fontSize;
                _text.fontSize = fontSize;
                _textDirty = true;
            }

            if (_appliedBold != settings.Bold)
            {
                _appliedBold = settings.Bold;
                _text.fontStyle = settings.Bold ? FontStyle.Bold : FontStyle.Normal;
                _textDirty = true;
            }

            if (_appliedColor != settings.TextColor)
            {
                _appliedColor = settings.TextColor;
                _text.color = settings.TextColor;
            }

            if (_appliedShadow != settings.UseShadow)
            {
                _appliedShadow = settings.UseShadow;
                _shadow.enabled = settings.UseShadow;
            }
        }

        private void ApplyLayout(Settings settings)
        {
            float x = Mathf.Clamp01(settings.PosX);
            float y = Mathf.Clamp01(settings.PosY);
            TextAlignMode align = settings.Align;

            if (_appliedPosX == x && _appliedPosY == y && _appliedAlign == align)
            {
                return;
            }

            _appliedPosX = x;
            _appliedPosY = y;
            _appliedAlign = align;

            // 屏幕坐标：X 从左到右 0~1，Y 从上到下 0~1（Unity 锚点 Y 向上，故取反）
            // Y 在上半屏时文字从锚点向下展开，在下半屏时文字从锚点向上展开，避免贴底时被屏幕裁掉
            bool bottomHalf = y > 0.5f;
            float pivotX;
            TextAnchor anchor;
            switch (align)
            {
                case TextAlignMode.左对齐:
                    pivotX = 0f;
                    anchor = bottomHalf ? TextAnchor.LowerLeft : TextAnchor.UpperLeft;
                    break;
                case TextAlignMode.居中:
                    pivotX = 0.5f;
                    anchor = bottomHalf ? TextAnchor.LowerCenter : TextAnchor.UpperCenter;
                    break;
                default:
                    pivotX = 1f;
                    anchor = bottomHalf ? TextAnchor.LowerRight : TextAnchor.UpperRight;
                    break;
            }

            var anchorPos = new Vector2(x, 1f - y);
            _textRect.anchorMin = anchorPos;
            _textRect.anchorMax = anchorPos;
            _textRect.pivot = new Vector2(pivotX, bottomHalf ? 0f : 1f);
            _textRect.anchoredPosition = Vector2.zero;
            _text.alignment = anchor;
            _textDirty = true;
        }

        private void ResizeToPreferred()
        {
            float width = _text.preferredWidth;
            float height = _text.preferredHeight;
            if (width > 0f && height > 0f)
            {
                _textRect.sizeDelta = new Vector2(Mathf.Ceil(width), Mathf.Ceil(height));
            }
        }
    }
}
