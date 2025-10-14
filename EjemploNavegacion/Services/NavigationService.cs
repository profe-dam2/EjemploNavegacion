using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Svg.Skia;
using CommunityToolkit.Mvvm.ComponentModel;
using EjemploNavegacion.ViewModels;
using EjemploNavegacion.Views;
using FluentAvalonia.UI.Controls;
using SvgImage = Svg.SvgImage;

namespace EjemploNavegacion.Services;

public partial class NavigationService : ObservableObject
{
    private NavigationViewItem homeItem;
    private NavigationViewItem item2;
    private NavigationViewItem item3;
    private NavigationViewItem ercillaItem;
    [ObservableProperty]
    private ContentControl? currentView;
    
    [ObservableProperty]
    public ObservableCollection<NavigationViewItem> menuItems=new();

    [ObservableProperty] 
    public NavigationViewItem? selectedItem;
    
    public NavigationService()
    {
        homeItem = new NavigationViewItem(){Content="Home", IconSource = new SymbolIconSource { Symbol = Symbol.Home }, Tag = "home"};
        item2 = new NavigationViewItem(){Content="Settings", IconSource = new SymbolIconSource { Symbol = Symbol.Settings }, Tag = "settings"};
        
        
        var bitmap = new Bitmap(AssetLoader.Open(new Uri("avares://EjemploNavegacion/Assets/hbo.png")));
        item3 = new NavigationViewItem()
        {
            Content = "Plataforma 1",
            IconSource = new ImageIconSource { Source = bitmap },
            Tag = "hbo"
        };
        
        bitmap = new Bitmap(AssetLoader.Open(new Uri("avares://EjemploNavegacion/Assets/ercilogo2.png")));
        ercillaItem = new NavigationViewItem()
        {
            Content = "Ercilla",
            IconSource = new ImageIconSource { Source = bitmap },
            Tag = "ercilla"
        };
        
        
        MenuItems.Add(homeItem);
        MenuItems.Add(item3);
        MenuItems.Add(ercillaItem);

        NavigateTo("home");
    }
    
    public void NavigateTo(string? tag)
    {
        if (tag is "home")
        {
            HomeView homeView = new HomeView();
            homeView.DataContext = new HomeViewModel();
            CurrentView = homeView;
            SelectedItem = homeItem;
            
        }else if (tag is "settings")
        {
            ConfigView configView = new ConfigView();
            configView.DataContext = new ConfigViewModel(this);
            CurrentView = configView;
            SelectedItem = item2;
        }else if (tag is "hbo")
        {
            CurrentView = new HBOView();
            SelectedItem = item3;
        }else if (tag is "ercilla")
        {
            ErcillaLoginView ercillaView = new ErcillaLoginView();
            ercillaView.DataContext = new ErcillaViewModel();
            CurrentView = ercillaView;
            SelectedItem = ercillaItem;
        }
    }
    
    partial void OnSelectedItemChanged(NavigationViewItem? value)
    {
        
        NavigateTo(value?.Tag?.ToString());
    }
}
