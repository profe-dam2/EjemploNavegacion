using System;
using System.ComponentModel.DataAnnotations;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DialogHostAvalonia;
using EjemploNavegacion.Models;
using EjemploNavegacion.Views.Dialogs;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace EjemploNavegacion.ViewModels;

public partial class RegisterDialogViewModel:  ViewModelBase
{

    [ObservableProperty] private User user = new();
    
    [RelayCommand]
    public void CloseRegisterDialog()
    {
        DialogHost.Close("RegisterDialog");
        
    }
    

    [RelayCommand]
    public  void RegisterUser()
    {
        if (User.Validate())
        {
            DialogHost.Close("RegisterDialog");
            DialogHost.Show(new ConfirmDialog(){DataContext = new ConfirmDialogViewModel()},"RegisterDialog");
        }
    }
    
}