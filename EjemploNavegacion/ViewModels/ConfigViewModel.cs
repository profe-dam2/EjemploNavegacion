using CommunityToolkit.Mvvm.Input;
using EjemploNavegacion.Services;

namespace EjemploNavegacion.ViewModels;

public partial class ConfigViewModel:ViewModelBase
{
    private NavigationService nav;
    public ConfigViewModel(NavigationService _nav)
    {
        nav = _nav;
    }
    
    [RelayCommand]
    private void GoToHome()
    {
        nav.NavigateTo("home");
    }
}