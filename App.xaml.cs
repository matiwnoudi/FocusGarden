using FocusGarden.Services;
using System.Diagnostics;

namespace FocusGarden;

public partial class App : Application
{
    public App()
    {
        // CRITICAL: Set up exception handlers FIRST, before anything else
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        
        try
        {
            Console.WriteLine("🚀 App Constructor: Starting initialization...");
            
            InitializeComponent();
            Console.WriteLine("✅ App Constructor: InitializeComponent completed");

            MainPage = new AppShell();
            Console.WriteLine("✅ App Constructor: AppShell created");
        }
        catch (Exception ex)
        {
            // Critical: Log to console first (always works)
            Console.WriteLine("═══════════════════════════════════");
            Console.WriteLine("💥 CRITICAL APP INIT ERROR");
            Console.WriteLine($"Type: {ex.GetType().Name}");
            Console.WriteLine($"Message: {ex.Message}");
            Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
            }
            Console.WriteLine("═══════════════════════════════════");
            
            // Try to log to file (may fail if FileLogger not ready)
            try
            {
                FileLogger.LogError("💥 CRITICAL APP INIT ERROR", ex);
            }
            catch (Exception logEx)
            {
                Console.WriteLine($"⚠️ Failed to log to file: {logEx.Message}");
            }
            
            // Don't re-throw - show error page instead
            MainPage = new ContentPage
            {
                Content = new Label
                {
                    Text = $"App initialization failed:\n\n{ex.Message}\n\nCheck console for details.",
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center,
                    Margin = new Thickness(20)
                }
            };
        }
    }

    private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        try
        {
            var exception = e.ExceptionObject as Exception;
            
            // Always log to console first
            Console.WriteLine("═══════════════════════════════════");
            Console.WriteLine("💥 UNHANDLED EXCEPTION (AppDomain)");
            if (exception != null)
            {
                Console.WriteLine($"Type: {exception.GetType().Name}");
                Console.WriteLine($"Message: {exception.Message}");
                Console.WriteLine($"StackTrace: {exception.StackTrace}");
                if (exception.InnerException != null)
                {
                    Console.WriteLine($"Inner: {exception.InnerException.Message}");
                }
            }
            else
            {
                Console.WriteLine($"ExceptionObject: {e.ExceptionObject}");
            }
            Console.WriteLine("═══════════════════════════════════");
            
            // Try to log to file
            if (exception != null)
            {
                FileLogger.LogError("💥 UNHANDLED EXCEPTION (AppDomain)", exception);
            }
            else
            {
                FileLogger.LogError("💥 UNHANDLED EXCEPTION (AppDomain)", new Exception(e.ExceptionObject?.ToString() ?? "Unknown error"));
            }
        }
        catch (Exception logEx)
        {
            // Even logging failed, at least we have console
            Console.WriteLine($"Failed to log exception: {logEx.Message}");
        }
    }

    private void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        try
        {
            Console.WriteLine("═══════════════════════════════════");
            Console.WriteLine("💥 UNOBSERVED TASK EXCEPTION");
            Console.WriteLine($"Message: {e.Exception.Message}");
            Console.WriteLine($"StackTrace: {e.Exception.StackTrace}");
            Console.WriteLine("═══════════════════════════════════");
            
            FileLogger.LogError("💥 UNOBSERVED TASK EXCEPTION", e.Exception);
            e.SetObserved(); // Exception'ı işaretle ki crash olmasın
        }
        catch (Exception logEx)
        {
            Console.WriteLine($"Failed to log task exception: {logEx.Message}");
            e.SetObserved(); // Still mark as observed
        }
    }
}





