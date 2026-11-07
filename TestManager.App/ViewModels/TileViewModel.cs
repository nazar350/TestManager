using CommunityToolkit.Mvvm.Input;
using System;
using System.Windows.Input;

namespace TestManager.App.ViewModels;

public class TileViewModel
{
    public string Title { get; }
    public string Subtitle { get; }
    public bool IsAddTile { get; }
    public bool IsClickable { get; }
    public ICommand ClickCommand { get; }

    // Кольорові плитки
    public string Status { get; init; } = string.Empty;
    public bool IsPassed => Status == "Passed";
    public bool IsFailed => Status == "Failed";
    public bool IsBlocked => Status == "Blocked";

    public TileViewModel(string title, string subtitle, bool isAddTile, bool isClickable, Action onClick)
    {
        Title = title;
        Subtitle = subtitle;
        IsAddTile = isAddTile;
        IsClickable = isClickable;
        ClickCommand = new RelayCommand(onClick);
    }
}