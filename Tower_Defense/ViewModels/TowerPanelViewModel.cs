using System;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using Tower_Defense.Models.Towers;
using Tower_Defense.Models.World;

namespace Tower_Defense.ViewModels;

/// <summary>
///     panel of the tower the player clicked on : to improve it, sell it or change its target
/// </summary>
public partial class TowerPanelViewModel(Tower tower, World world, Action onClose) : ViewModelBase
{
    // place of the current strategy of the tower in the catalog
    private int _strategyIndex = Catalog.Strategies
        .Select(create => create(tower.Position).GetType())
        .ToList()
        .IndexOf(tower.Strategy.GetType());

    public string Color => tower.Color;
    public string Title => $"Tour niveau {tower.Level}";
    public string UpgradeText => tower.CanUpgrade ? $"Améliorer ({tower.UpgradeCost} or)" : "Niveau maximum";
    public string SellText => $"Vendre ({tower.GoldValue()} or)";

    public string StrategyText => $"Cible : {tower.Strategy.Name}";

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

    /// <summary>gives the next strategy of the list to the tower</summary>
    [RelayCommand]
    private void ChangeStrategy()
    {
        _strategyIndex = (_strategyIndex + 1) % Catalog.Strategies.Count;
        tower.Strategy = Catalog.Strategies[_strategyIndex](tower.Position);
        OnPropertyChanged(nameof(StrategyText));
    }

    [RelayCommand]
    private void Close() => onClose();

    /// <summary>called at every tick : the upgrade button depends on the gold of the player</summary>
    public void RefreshUpgrade() => UpgradeCommand.NotifyCanExecuteChanged();
}
