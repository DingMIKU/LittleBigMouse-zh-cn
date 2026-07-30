using System.Collections.Generic;
using HLab.Mvvm.Annotations;
using LittleBigMouse.Ui.Avalonia.Options;

namespace LittleBigMouse.Ui.Avalonia.Controls;

public class LocationControlViewModelDesign : IDesignViewModel
{
    public List<ListItem> AlgorithmList { get; } = new()
    {
        new ("strait","直线","简单且 CPU 占用极低的过渡方式。"),
        new ("cross","过拐角","按方向自然过渡，允许穿越屏幕拐角。"),

    };

    public object SelectedAlgorithm { get; set; } = "strait";
}