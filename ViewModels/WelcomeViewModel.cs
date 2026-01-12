using System.Windows.Input;

namespace FocusGarden.ViewModels;

public class WelcomeViewModel : BaseViewModel
{
    public ICommand GoToLoginCommand { get; }
    public ICommand GoToRegisterCommand { get; }

    public WelcomeViewModel()
    {
        GoToLoginCommand = new Command(ExecuteGoToLogin);
        GoToRegisterCommand = new Command(ExecuteGoToRegister);
    }

    private async void ExecuteGoToLogin()
    {
        await Shell.Current.GoToAsync("//LoginPage");
    }

    private async void ExecuteGoToRegister()
    {
        await Shell.Current.GoToAsync("//RegisterPage");
    }
}
