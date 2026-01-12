using FocusGarden.Views;
using FocusGarden.Services;

namespace FocusGarden;

public partial class AppShell : Shell
{
    public AppShell()
    {
        try
        {
            InitializeComponent();
            
            // ShopPage route kaydı
            Routing.RegisterRoute(nameof(ShopPage), typeof(ShopPage));
            
            // GardenPage route kaydı
            Routing.RegisterRoute(nameof(GardenPage), typeof(GardenPage));
            
            // Uygulama başlangıcında WelcomePage'e git - null check
            if (Items != null && Items.Count > 0)
            {
                CurrentItem = Items[0]; // WelcomePage
            }
            else
            {
                Console.WriteLine("⚠️ AppShell: Items is null or empty");
                FileLogger.LogWarning("⚠️ AppShell: Items is null or empty");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"💥 AppShell Constructor Error: {ex.Message}");
            Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            FileLogger.LogError("💥 AppShell Constructor Error", ex);
            throw; // Re-throw to be caught by App
        }
    }
}





