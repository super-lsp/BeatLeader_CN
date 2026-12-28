# BeatLeader 排行榜（BeatLeader）简体中文汉化

Beat Saber 插件 [BeatLeader](https://github.com/BeatLeader/beatleader-mod) 的简体中文汉化。BeatLeader 全球排行榜、星数难度、公会与活动、歌单及回放查看器。

- 游戏内显示名：**BeatLeader 排行榜**
- 上游基线：BeatLeader/beatleader-mod `v0.9.33`（`28ec921`），版本 `0.9.33`
- manifest 声明适配游戏版本：`1.40.2`
- 汉化：**super-lsp**
- 发布仓库：<https://github.com/super-lsp/BeatLeader_CN>（分支 `汉化-1.40.2`，Release `v0.9.33-zh`）

## 汉化内容

- 补齐并统一 `Localization.json` 全部 69 条词条的中文翻译（原 6 条缺少简体中文）。
- 汉化 31 个 BSML 界面的 70 处标题、按钮、设置项与提示文案，并同步 `BeatmapSelector.cs` 的标签比较逻辑。
- 汉化 C# 硬编码玩家可见文案：菜单/流程标题、语言名称、谱面排位状态、BetterSongList 排序筛选名、回放列表状态、下载/投票/活动/新闻/布局编辑器/回放设置及网络错误提示等。
- manifest 显示名改为「BeatLeader 排行榜」、作者追加「汉化：super-lsp」、简介中文化。

- 复用并扩展 `Source/0_Harmony/UIPatches/LocalizationPatches.cs`（`PreProcessTextPatch`）：对包含中文的 TMP 文本全局包裹 `<font=NotoSansSC-SemiBold SDF>` 中文字体兜底（仅富文本控件生效）。
- 保留内部枚举/配置值、API 路径、BSR/BeatSaver 标识、Playlist 文件名及比较用字符串不变；BetterSongList 动态类型名改用独立 ASCII 标识。

详细修改文件清单见 [`docs/汉化说明.md`](docs/汉化说明.md)，术语对照见 [`docs/术语表.md`](docs/术语表.md)。

## 安装

1. 退出 Beat Saber，备份 `Beat Saber\Plugins\BeatLeader.dll`（若存在）。
2. 下载 Release 中的 `BeatLeader.dll` 复制到 `Beat Saber\Plugins\`，或解压 `BeatLeader-0.9.33-zh.zip` 到游戏根目录（内含 `Plugins/BeatLeader.dll`）。
3. 启动游戏即可看到中文界面。

依赖：

- `SongCore` ^3.15.2
- `LeaderboardCore` ^1.7.0
- `BeatSaberMarkupLanguage` ^1.6.6
- `BSIPA` ^4.2.2
- `SiraUtil` ^3.1.0
- `BS Utils` ^1.12.1
- `System.IO.Compression` ^4.6.0
- `System.IO.Compression.FileSystem` ^4.6.0

完整步骤与卸载说明见 [`docs/安装说明.md`](docs/安装说明.md)。

## 发布附件

- `BeatLeader.dll`：可直接放入 `Plugins/` 的汉化 DLL
- `BeatLeader-0.9.33-zh.zip`：安装包（`Plugins/BeatLeader.dll`）
- `BeatLeader-0.9.33-zh-src.zip`：汉化源码包
- `BeatLeader-zh.diff`：相对上游 `v0.9.33` 的补丁

## 构建说明

源码基于上游工程结构，仅本地化玩家可见文本、manifest 元数据并加入 CJK 字体兜底。如需本地重新构建，按上游 README 配置 Beat Saber 引用路径与 .NET SDK 后编译即可；本地化版本在 1.40.8 参考程序集环境构建通过。构建产物的本地校验见 [`docs/交付证明.md`](docs/交付证明.md)。

## 身份策略

与官方同名替换（`id=BeatLeader`、`BeatLeader.dll`、显示名「BeatLeader 排行榜」），配置目录与其他模组依赖自然沿用；管理器更新官方版后重新覆盖汉化 DLL 即可。

## 上游与授权

上游代码与许可证见 <https://github.com/BeatLeader/beatleader-mod> 与仓库内 `LICENSE`（如有）；本仓库仅提供简体中文汉化，遵循上游许可证。
