using CommunityToolkit.Mvvm.ComponentModel;

namespace Tower_Defense.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial ViewModelBase CurrentPage { get; set; } = new StartGameViewModel();
}