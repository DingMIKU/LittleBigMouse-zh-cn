// 本地化 release notes：原版 GitHub release body 是英文，
// 在汉化版里显示给用户前查这个表，命中就替换成中文。
// 查不到的版本保持原文（不破坏上游 release body）。
namespace LittleBigMouse.Plugins;

public static class LocalizedReleaseNotes
{
    static readonly Dictionary<string, string> _notes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["5.6.0"] =
            "💜 如果 Little Big Mouse 对您有帮助，欢迎 [赞助项目](https://github.com/sponsors/mgth)。\n\n" +
            "\n" +
            "## 本版本变化\n" +
            "* CI：每次构建都编译安装器，不再仅在 tag 时构建 — @mgth [#521](https://github.com/mgth/LittleBigMouse/pull/521)\n" +
            "* 边框阻力：自由绘制分区，移动和拖动有独立设置 — @mgth [#522](https://github.com/mgth/LittleBigMouse/pull/522)\n" +
            "* 跑测试套件，移除阻止它们运行的 C++ hook — @mgth [#524](https://github.com/mgth/LittleBigMouse/pull/524)\n" +
            "* 实时更新：编辑时直接感受布局效果，无需先应用 — @mgth [#525](https://github.com/mgth/LittleBigMouse/pull/525)\n" +
            "* README：按当前实际描述底部工具栏 — @mgth [#527](https://github.com/mgth/LittleBigMouse/pull/527)\n" +
            "* 脱困快捷键：用键盘从被困住的鼠标位置脱困 — @mgth [#528](https://github.com/mgth/LittleBigMouse/pull/528)\n" +
            "* 按键盘显示习惯显示快捷键 — @mgth [#529](https://github.com/mgth/LittleBigMouse/pull/529)\n" +
            "* 退出未保存布局前先询问 — @mgth [#530](https://github.com/mgth/LittleBigMouse/pull/530)\n" +
            "* 按系统布局放置显示器时保留偏移量 — @mgth [#531](https://github.com/mgth/LittleBigMouse/pull/531)\n" +
            "\n" +
            "\n" +
            "**完整变更日志**：https://github.com/mgth/LittleBigMouse/compare/v5.5.2...v5.6.0",
    };

    /// <summary>
    /// 查表替换 release body 为中文。找不到时返回原文。
    /// </summary>
    public static string Translate(Version version, string original)
    {
        if (version == null || string.IsNullOrEmpty(original)) return original;
        var key = $"{version.Major}.{version.Minor}.{version.Build}";
        // 三段版本号查不到就试两段（5.6 也命中 5.6.0）
        if (_notes.TryGetValue(key, out var note)) return note;
        var shortKey = $"{version.Major}.{version.Minor}";
        if (_notes.TryGetValue(shortKey, out note)) return note;
        return original;
    }
}
