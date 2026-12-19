using System;
using CommunityToolkit.Mvvm.Input;

namespace Tower_Defense.ViewModels;

/// <summary>
///     main menu of the game
/// </summary>
public partial class MenuViewModel(Action onStart) : ViewModelBase
{
    [RelayCommand]
    private void StartGame() => onStart();
}
