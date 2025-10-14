using Avalonia;
using Avalonia.Controls;
using EjemploNavegacion.ViewModels;


namespace EjemploNavegacion.Views.Dialogs;

public partial class RegisterDialog : UserControl
{
    public RegisterDialog()
    {
        InitializeComponent();
        //DataContext = new RegisterDialogViewModel();
    }
}