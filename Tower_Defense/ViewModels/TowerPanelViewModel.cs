using System;
using CommunityToolkit.Mvvm.Input;
using Tower_Defense.Models.Towers;
using Tower_Defense.Models.World;

namespace Tower_Defense.ViewModels;

/// <summary>
///     panel of the tower the player clicked on : to improve it or sell it
/// </summary>
public partial class TowerPanelViewModel(Tower tower, World world, Action onClose) : ViewModelBase
{
    public string Color => tower.Color;
    public string Title => $"Tour niveau {tower.Level}";
    public string UpgradeText => tower.CanUpgrade ? $"Améliorer ({tower.UpgradeCost} or)" : "Niveau maximum";
    public string SellText => $"Vendre ({tower.GoldValue()} or)";

    private bool CanUpgrade => tower.CanUpgrade && world.Budget >= tower.UpgradeCost;

    [RelayCommand(CanExecute = nameof(CanUpgrade))]
    private void Upgrade()
    {
        world.Upgrade(tower);
        OnPropertyChanged(string.Empty);   // every text of the panel can change
        RefreshUpgrade();
    }

    [RelayCommand]
    private void Sell()
    {
        world.Sell(tower);
        onClose();
    }

    [RelayCommand]
    private void Close() => onClose();

    /// <summary>called at every tick : the upgrade button depends on the gold of the player</summary>
    public void RefreshUpgrade() => UpgradeCommand.NotifyCanExecuteChanged();
}
