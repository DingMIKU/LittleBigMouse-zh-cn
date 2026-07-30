using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LittleBigMouse.Ui.Avalonia.Controls;

/// <summary>
/// Confirmation shown before attaching or detaching a monitor. The XAML holds the
/// detach wording; the attach variant swaps the texts in <see cref="ShowAttachAsync"/>.
/// </summary>
public partial class MonitorWarningDialog : Window
{
    bool _confirmed;

    public MonitorWarningDialog()
    {
        InitializeComponent();
    }

    void OnCancelClick(object? sender, RoutedEventArgs e) => Close(false);

    void OnConfirmClick(object? sender, RoutedEventArgs e)
    {
        _confirmed = true;
        Close(true);
    }

    public static Task<(bool Confirmed, bool DontShowAgain)> ShowDetachAsync(Window? owner)
        => new MonitorWarningDialog().ShowAsync(owner);

    public static Task<(bool Confirmed, bool DontShowAgain)> ShowAttachAsync(Window? owner)
    {
        var dialog = new MonitorWarningDialog
        {
            Title = "附加显示器"
        };
        dialog.HeadingText.Text = "将此显示器附加到桌面？";
        dialog.BodyText.Text = "LittleBigMouse 将使用上次保存的位置、分辨率、方向和刷新率重新启用此显示器。如果这些参数已不再匹配你的当前设置，显示器可能进入不支持的模式，或其它屏幕的分辨率发生变化。";
        dialog.RecoveryTitle.Text = "如果屏幕变黑或配置错误：";
        dialog.ConfirmButton.Content = "附加";

        return dialog.ShowAsync(owner);
    }

    public static Task<(bool Confirmed, bool DontShowAgain)> ShowMakePrimaryAsync(Window? owner)
    {
        var dialog = new MonitorWarningDialog
        {
            Title = "设为主显示器"
        };
        dialog.HeadingText.Text = "将这个显示器设为主显示器？";
        dialog.BodyText.Text = "Windows 将桌面锚定在主显示器上：所有显示器的位置都会变化，已打开的窗口可能移动，任务栏会迁移到新的主显示器。LittleBigMouse 会相应地重新锚定它的布局。";
        dialog.RecoveryTitle.Text = "撤销方法：";
        dialog.Step1.Text = "在原主显示器上点击「设为主显示器」，或在「设置 > 系统 > 显示」中选中并勾选「作为主显示器」。";
        dialog.Step2.IsVisible = false;
        dialog.Step3.IsVisible = false;
        dialog.ConfirmButton.Content = "设为主显示器";

        return dialog.ShowAsync(owner);
    }

    /// <summary>
    /// Confirmation before pushing the LBM physical layout to the system display
    /// configuration. <paramref name="offerScale"/> shows the scale checkbox (Wayland
    /// only: Windows has no supported API to change per-monitor scaling).
    /// </summary>
    public static async Task<(bool Confirmed, bool AdjustScale)> ShowApplyLayoutAsync(Window? owner, bool offerScale)
    {
        var dialog = new MonitorWarningDialog
        {
            Title = "应用布局到系统"
        };
        dialog.HeadingText.Text = "将该布局应用到系统配置？";
        dialog.BodyText.Text = "显示器位置将根据物理布局重新计算并立即应用到系统。系统无法表示边框或间隙：相邻显示器会紧贴在一起，按物理交叉点对齐。";
        dialog.RecoveryTitle.Text = "如果结果异常：";
        dialog.Step1.Text = "1. 在系统显示设置中重新排列显示器，或使用「从 Windows 配置导入」将系统布局重新导入 LittleBigMouse。";
        dialog.Step2.IsVisible = false;
        dialog.Step3.IsVisible = false;
        dialog.DontShowAgainCheckBox.IsVisible = false;
        dialog.ScaleCheckBox.IsVisible = offerScale;
        dialog.ConfirmButton.Content = "应用";

        var (confirmed, _) = await dialog.ShowAsync(owner);
        return (confirmed, confirmed && dialog.ScaleCheckBox.IsChecked == true);
    }

    public static async Task ShowFailureAsync(Window? owner, string action)
    {
        var dialog = new MonitorWarningDialog
        {
            Title = "显示器配置更改失败"
        };
        dialog.HeadingText.Text = $"系统无法{action}。";
        dialog.BodyText.Text = "LittleBigMouse 已停止操作并恢复上次的桌面配置。未应用任何部分显示器布局。";
        dialog.RecoveryTitle.Text = "下一步：";
        dialog.Step1.Text = "打开系统显示设置，确认每台显示器都已连接并使用支持的模式，然后重试。";
        dialog.Step2.IsVisible = false;
        dialog.Step3.IsVisible = false;
        dialog.DontShowAgainCheckBox.IsVisible = false;
        // The hidden CancelButton carries IsCancel: move it to the visible OK
        // button so Escape still closes the dialog.
        dialog.CancelButton.IsVisible = false;
        dialog.ConfirmButton.Content = "确定";
        dialog.ConfirmButton.IsCancel = true;
        dialog.ConfirmButton.IsDefault = true;
        await dialog.ShowAsync(owner);
    }

    /// <summary>
    /// Returns whether the user confirmed the action, and whether the warning
    /// should be hidden from now on (only honoured when confirmed).
    /// The app runs without an ApplicationLifetime, so the owner may be missing:
    /// in that case the dialog is still shown, centered on screen.
    /// </summary>
    async Task<(bool Confirmed, bool DontShowAgain)> ShowAsync(Window? owner)
    {
        if (owner != null)
        {
            await ShowDialog(owner);
        }
        else
        {
            var closed = new TaskCompletionSource();
            Closed += (_, _) => closed.TrySetResult();
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Show();
            await closed.Task;
        }

        return (_confirmed, _confirmed && DontShowAgainCheckBox.IsChecked == true);
    }
}
