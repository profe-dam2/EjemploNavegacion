using System;
using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;

namespace EjemploNavegacion.Models;

public partial class User: ObservableValidator
{

    [ObservableProperty]
    [Required(ErrorMessage = "El usuario es obligatorio")]
    private string usuario=string.Empty;
    
    
    [ObservableProperty]
    [Required]
    [Range(typeof(DateTime), "1900-01-01", "2007-12-31", ErrorMessage = "Debes tener al menos 18 años")]
    private DateTime fechaNacimiento=DateTime.Today;
    
    
    [ObservableProperty]
    [Required(ErrorMessage = "La contraseña es obligatoria")]
    private string password = string.Empty;
    
    
    private string passwordConfirm = string.Empty;
    [Required(ErrorMessage = "Confirma la contraseña")]
    [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
    public string PasswordConfirm
    {
        get => passwordConfirm;
        set => SetProperty(ref passwordConfirm, value, true);
    }

    public bool Validate()
    {
        ValidateAllProperties();
        return !HasErrors;
    }
   
}