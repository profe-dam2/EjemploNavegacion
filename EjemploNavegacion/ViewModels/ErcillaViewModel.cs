using System;
using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EjemploNavegacion.Views.Dialogs;
using DialogHostAvalonia;
namespace EjemploNavegacion.ViewModels;

public partial class ErcillaViewModel: ViewModelBase
{
    [ObservableProperty] private string _greeting = "Welcome to Avalonia!";
    [ObservableProperty] private bool isRegisterDialogOpen = true;
    [ObservableProperty] private bool isRecoverPassDialogOpen = true;
    
    
    
    [ObservableProperty]
    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "Formato de correo no válido")]
    private string email=string.Empty;

    [RelayCommand]
    public void Aceptar()
    {
        ValidateAllProperties();

        if (HasErrors)
        {
            foreach (var err in GetErrors(nameof(Email)))
                Console.WriteLine(err);
            return;
        }

        Console.WriteLine($"Correo válido: {Email}");
    }
    
    [RelayCommand]
    public void AbrirRegistroDialog()
    {
        var dialog = new RegisterDialog
        {
            DataContext = new RegisterDialogViewModel()
        };

        DialogHost.Show(dialog, "RegisterDialog");
    }
    
    [RelayCommand]
    public void OpenRecoverPassDialog()
    {
        IsRecoverPassDialogOpen = true;
    }
    
    [RelayCommand]
    public void CloseRecoverPassDialog()
    {
        IsRecoverPassDialogOpen = false;
    }
}
