using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using EjemploNavegacion.Services;
using EjemploNavegacion.Views;
using FluentAvalonia.UI.Controls;

namespace EjemploNavegacion.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    
    [ObservableProperty]
    private NavigationService navigation;
    
    public MainViewModel(NavigationService _nav)
    {
        Navigation = _nav;
    }

    
}