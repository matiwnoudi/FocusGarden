using System.Windows.Input;
using FocusGarden.Models.Database;
using FocusGarden.Services;
using System.Diagnostics;

namespace FocusGarden.ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private readonly LocalDatabaseService _database;
    
    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
    private bool _isLoading = false;

    public string FullName
    {
        get => _fullName;
        set => SetProperty(ref _fullName, value);
    }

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

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set => SetProperty(ref _confirmPassword, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public ICommand RegisterCommand { get; }
    public ICommand GoToLoginCommand { get; }

    public RegisterViewModel(LocalDatabaseService database)
    {
        _database = database;
        RegisterCommand = new Command(ExecuteRegister);
        GoToLoginCommand = new Command(ExecuteGoToLogin);
    }

    private async void ExecuteRegister()
    {
        // Prevent multiple simultaneous calls
        if (IsLoading) return;

        // Validation
        if (string.IsNullOrWhiteSpace(FullName) || 
            string.IsNullOrWhiteSpace(Email) || 
            string.IsNullOrWhiteSpace(Password) || 
            string.IsNullOrWhiteSpace(ConfirmPassword))
        {
            await ShowAlert("❌ Error", "Please fill in all fields.");
            return;
        }

        if (Password != ConfirmPassword)
        {
            await ShowAlert("❌ Error", "Passwords don't match!");
            return;
        }

        if (Password.Length < 6)
        {
            await ShowAlert("❌ Error", "Password must be at least 6 characters.");
            return;
        }

        IsLoading = true;

        try
        {
            // Check if email already exists
            var existingUser = await _database.GetUserByEmailAsync(Email);
            if (existingUser != null)
            {
                await ShowAlert("❌ Error", "This email is already registered!");
                IsLoading = false;
                return;
            }

            // Create new user
            var newUser = new User
            {
                FullName = FullName,
                Email = Email,
                Password = Password, // Note: In production, hash this!
                CoinBalance = 0,
                CreatedAt = DateTime.Now
            };

            var userId = await _database.CreateUserAsync(newUser);

            if (userId > 0)
            {
                // Save user session
                Preferences.Set("CurrentUserId", userId);
                Preferences.Set("CurrentUserEmail", Email);

                await ShowAlert("✅ Success", $"Welcome {FullName}! Your account has been created.");
                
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
                await ShowAlert("❌ Error", "Registration failed. Please try again.");
            }
        }
        catch (Exception ex)
        {
            // Detailed error logging to file and console
            FileLogger.LogError("❌ REGISTRATION ERROR", ex);

            // Show detailed error to user
            var userMessage = $"Registration failed:\n\n{ex.Message}";
            if (ex.InnerException != null)
            {
                userMessage += $"\n\nDetails: {ex.InnerException.Message}";
            }

            // Check for common SQLite errors
            if (ex.Message.Contains("UNIQUE constraint") || ex.Message.Contains("duplicate"))
            {
                userMessage = "This email is already registered. Please use a different email.";
            }
            else if (ex.Message.Contains("database") || ex.Message.Contains("SQLite"))
            {
                userMessage = $"Database error: {ex.Message}\n\nPlease try again or restart the app.";
            }

            await ShowAlert("❌ Registration Error", userMessage);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async void ExecuteGoToLogin()
    {
        try
        {
            if (Shell.Current != null)
            {
                await Shell.Current.GoToAsync("//LoginPage");
            }
        }
        catch (Exception ex)
        {
            FileLogger.LogError("❌ Navigation to LoginPage failed", ex);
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
