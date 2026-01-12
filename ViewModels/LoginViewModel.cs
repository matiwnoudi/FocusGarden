using System.Windows.Input;
using FocusGarden.Services;
using System.Diagnostics;

namespace FocusGarden.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly LocalDatabaseService _database;
    
    private string _email = string.Empty;
    private string _password = string.Empty;
    private bool _isLoading = false;

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public ICommand LoginCommand { get; }
    public ICommand GoToRegisterCommand { get; }

    public LoginViewModel(LocalDatabaseService database)
    {
        _database = database;
        LoginCommand = new Command(ExecuteLogin);
        GoToRegisterCommand = new Command(ExecuteGoToRegister);
    }

    private async void ExecuteLogin()
    {
        // Prevent multiple simultaneous calls
        if (IsLoading) return;

        // Validation
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            await ShowAlert("❌ Error", "Please enter email and password.");
            return;
        }

        IsLoading = true;

        try
        {
            // Authenticate against database
            var user = await _database.AuthenticateUserAsync(Email, Password);

            if (user != null)
            {
                // Save session
                Preferences.Set("CurrentUserId", user.Id);
                Preferences.Set("CurrentUserEmail", user.Email);
                Preferences.Set("CurrentUserCoins", user.CoinBalance);

                FileLogger.LogInfo($"✅ Login successful: {user.Email} (ID: {user.Id}, Coins: {user.CoinBalance})");

                // Navigate to main page - with null check
                if (Shell.Current != null)
                {
                    await Shell.Current.GoToAsync("//MainPage");
                }
                else
                {
                    FileLogger.LogError("❌ Shell.Current is null during navigation");
                    await ShowAlert("❌ Error", "Navigation failed. Please restart the app.");
                }
            }
            else
            {
                await ShowAlert("❌ Login Failed", "Invalid email or password.");
            }
        }
        catch (Exception ex)
        {
            // Detailed error logging to file and console
            FileLogger.LogError("❌ LOGIN ERROR", ex);

            // Show detailed error to user
            var userMessage = $"Login failed:\n\n{ex.Message}";
            if (ex.InnerException != null)
            {
                userMessage += $"\n\nDetails: {ex.InnerException.Message}";
            }

            await ShowAlert("❌ Login Error", userMessage);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async void ExecuteGoToRegister()
    {
        try
        {
            if (Shell.Current != null)
            {
                await Shell.Current.GoToAsync("//RegisterPage");
            }
        }
        catch (Exception ex)
        {
            FileLogger.LogError("❌ Navigation to RegisterPage failed", ex);
        }
    }

    private async Task ShowAlert(string title, string message)
    {
        if (Application.Current?.MainPage != null)
        {
            await Application.Current.MainPage.DisplayAlert(title, message, "OK");
        }
    }
}
