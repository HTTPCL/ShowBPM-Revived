# ShowBPM Revived

A Dance of Fire and Ice（冰与火之舞）的 UMM Mod，在游戏内实时显示 **方块 BPM（Tile BPM）** 与 **实际 BPM（Actual / Real BPM）**。

本项目是 [ShowBPM](https://github.com/FLOWERs-Modding/ADOFAI_ShowBPM)（原作者 [NoBrain0917](https://github.com/NoBrain0917)）的翻新版/续作，界面与功能均针对新版游戏和 UMM 重新实现。

## 功能

- 实时显示 **方块 BPM** = 谱面基础 BPM × 音高倍率 × 当前方块速度倍率
- 实时显示 **实际 BPM** = 60 × 音高倍率 ÷ 当前方块到下一方块的真实时间间隔（自动涵盖多行星、中旋、Hold、变速等）
- 所有设置均在 UMM（Unity Mod Manager）设置面板中调整，自动保存到 `Settings.xml`：
  - **显示项目**：分别开关方块 BPM / 实际 BPM
  - **自定义文字**：两行文字模板，`{value}` 为 BPM 数值占位符；不写占位符时数值自动追加在末尾
  - **字号**：12–120（按 1920×1080 参考分辨率缩放）
  - **自由摆放**：水平 X / 垂直 Y 各有滑动条 + 数值输入框（0~1，保留 3 位小数）
  - **对齐方式**：左对齐 / 居中 / 右对齐
  - **小数位数**：0–3
  - **自定义颜色**：
    - 纯色
    - 双色渐变（主颜色 → 次颜色，支持水平 / 垂直方向）
    - 渐进变色（色相随时间循环）
    - 双色渐变 + 渐进变色（渐变动画）
    - 可调变色速度（每秒循环圈数）
  - **文字阴影 / 加粗**

## 安装

1. 安装 [Unity Mod Manager](https://www.nexusmods.com/site/mods/21) 并选择 A Dance of Fire and Ice。
2. 下载 [Releases](https://github.com/HTTPCL/ShowBPM-Revived/releases) 中的压缩包，拖入 UMM 的 Mods 页面（或解压到游戏 `Mods/` 目录）。
3. 进入游戏，按 `Ctrl+F10` 打开 UMM，在 Mod 列表中配置 **ShowBPM Revived**。

## 从源码构建

环境要求：.NET SDK、A Dance of Fire and Ice 游戏本体（当前适配游戏 3.4.2）。

```bash
dotnet build -c Release
```

默认游戏目录为 `E:\SteamLibrary\steamapps\common\A Dance of Fire and Ice`，可通过 MSBuild 属性覆盖：

```bash
dotnet build -c Release -p:GameDir="你的游戏路径"
```

构建产物位于 `bin/Release/ShowBPMRevived.dll` 与 `Info.json`，将两者放入游戏 `Mods/ShowBPMRevived/` 即可。

## 署名与致谢

- 原作者 / Original author: **NoBrain0917**（[ShowBPM](https://github.com/FLOWERs-Modding/ADOFAI_ShowBPM)）
- 翻新与维护 / Revived & maintained by: **HTTPCL**

## AI 使用声明 / AI Usage Disclosure

本项目在开发过程中使用了 AI 编程助手（TraeCode）辅助生成与修改部分代码、文档及打包流程；所有内容均由维护者 HTTPCL 审核、测试并负责发布。

Parts of the code, documentation and packaging workflow in this project were developed with the assistance of an AI coding assistant (TraeCode). All content is reviewed, tested and maintained by HTTPCL.

## License

[MIT](LICENSE)
