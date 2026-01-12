using System.Windows.Input;
using Microsoft.Maui.Dispatching;
using FocusGarden.Models;
using FocusGarden.Services;

namespace FocusGarden.ViewModels;

public class MainViewModel : BaseViewModel
{
    private readonly ISoundService _soundService;
    private readonly LocalDatabaseService _database;
    private TimeSpan _remainingTimeSpan = TimeSpan.FromMinutes(25);
    private TimeSpan _originalTime = TimeSpan.FromMinutes(25);
    private string _remainingTime = "25:00";
    private double _progress = 0.0;
    private bool _isRunning = false;
    private string _currentPlantImage = "seed.png";
    private string _plantStageText = "Tohum";
    private bool _isCompleted = false;
    private string _completionMessage = string.Empty;
    
    // Coin Economy Properties
    private double _selectedMinutes = 25;
    private int _totalCoins = 0;
    private int _estimatedCoins = 250;
    private string _estimatedCoinsText = "Tahmini Kazanç: 250 Coin";
    private int _lastCoinMinute = 0; // Son coin verilen dakikayı takip eder

    private IDispatcherTimer? _timer;
    
    // Coin Constants
    private const int CoinsPerMinute = 10;

    public string RemainingTime
    {
        get => _remainingTime;
        set => SetProperty(ref _remainingTime, value);
    }

    public double Progress
    {
        get => _progress;
        set => SetProperty(ref _progress, value);
    }

    public bool IsRunning
    {
        get => _isRunning;
        set => SetProperty(ref _isRunning, value);
    }

    public string CurrentPlantImage
    {
        get => _currentPlantImage;
        set => SetProperty(ref _currentPlantImage, value);
    }

    public string PlantStageText
    {
        get => _plantStageText;
        set => SetProperty(ref _plantStageText, value);
    }

    public bool IsCompleted
    {
        get => _isCompleted;
        set => SetProperty(ref _isCompleted, value);
    }

    public string CompletionMessage
    {
        get => _completionMessage;
        set => SetProperty(ref _completionMessage, value);
    }

    public double SelectedMinutes
    {
        get => _selectedMinutes;
        set
        {
            if (SetProperty(ref _selectedMinutes, value))
            {
                OnTimerDurationChanged();
            }
        }
    }

    public int TotalCoins
    {
        get => _totalCoins;
        set
        {
            if (SetProperty(ref _totalCoins, value))
            {
                // Sync with InventoryService
                InventoryService.Instance.TotalCoins = value;
                
                // Save to Preferences (fast)
                Preferences.Set("CurrentUserCoins", value);
                
                // Save to Database (persistent)
                _ = SaveCoinsToDatabase(value);
                
                // Save inventory
                InventoryService.Instance.SaveData();
            }
        }
    }

    private async Task SaveCoinsToDatabase(int coins)
    {
        var userId = Preferences.Get("CurrentUserId", 0);
        if (userId > 0)
        {
            await _database.UpdateUserCoinsAsync(userId, coins);
        }
    }

    public int EstimatedCoins
    {
        get => _estimatedCoins;
        set => SetProperty(ref _estimatedCoins, value);
    }

    public string EstimatedCoinsText
    {
        get => _estimatedCoinsText;
        set => SetProperty(ref _estimatedCoinsText, value);
    }

    public ICommand StartCommand { get; }
    public ICommand StopCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand GoToShopCommand { get; }
    public ICommand GoToGardenCommand { get; }

    public MainViewModel(ISoundService soundService, LocalDatabaseService database)
    {
        _soundService = soundService;
        _database = database;
        
        StartCommand = new Command(ExecuteStart, () => !IsRunning);
        StopCommand = new Command(ExecuteStop, () => IsRunning);
        ResetCommand = new Command(ExecuteReset);
        GoToShopCommand = new Command(ExecuteGoToShop);
        GoToGardenCommand = new Command(ExecuteGoToGarden);
        
        // Load user data from preferences/database
        LoadUserData();
        
        // Initialize with default values
        OnTimerDurationChanged();
    }

    private void LoadUserData()
    {
        // Load coins from preferences (set during login)
        var savedCoins = Preferences.Get("CurrentUserCoins", 0);
        TotalCoins = savedCoins;
        
        // Load inventory from JSON (keeping this for now)
        var userData = UserDataService.Instance.LoadUserData();
        if (userData != null)
        {
            InventoryService.Instance.LoadData(userData);
        }
        else
        {
            InventoryService.Instance.InitializeDefault();
        }
        
        System.Diagnostics.Debug.WriteLine($"📊 User data loaded: {TotalCoins} coins");
    }

    private async void ExecuteGoToShop()
    {
        try
        {
            if (Shell.Current != null)
            {
                // ShopPage'e git ve coin bilgisini geç
                await Shell.Current.GoToAsync($"ShopPage?coins={TotalCoins}");
            }
        }
        catch (Exception ex)
        {
            FileLogger.LogError("❌ Navigation to ShopPage failed", ex);
        }
    }

    private async void ExecuteGoToGarden()
    {
        try
        {
            if (Shell.Current != null)
            {
                // GardenPage'e git
                await Shell.Current.GoToAsync("GardenPage");
            }
        }
        catch (Exception ex)
        {
            FileLogger.LogError("❌ Navigation to GardenPage failed", ex);
        }
    }

    private void OnTimerDurationChanged()
    {
        if (!IsRunning)
        {
            // Seçilen süreyi hem original hem de remaining olarak ayarla
            _originalTime = TimeSpan.FromMinutes(SelectedMinutes);
            _remainingTimeSpan = _originalTime;
            
            // Ekran güncellemelerini yap
            UpdateTimeDisplay();
            UpdateProgress();
            CalculateEstimatedCoins();
        }
    }

    private void CalculateEstimatedCoins()
    {
        EstimatedCoins = (int)SelectedMinutes * CoinsPerMinute;
        EstimatedCoinsText = $"Tahmini Kazanç: {EstimatedCoins} Coin";
    }

    private void ExecuteStart()
    {
        if (IsRunning) return;

        // KRITIK: Timer başlatmadan ÖNCE, Slider'dan gelen güncel süreyi ayarla
        _originalTime = TimeSpan.FromMinutes(SelectedMinutes);
        _remainingTimeSpan = _originalTime;
        
        IsRunning = true;
        _lastCoinMinute = 0; // Yeni oturum başladığında sıfırla

        _timer = Application.Current?.Dispatcher.CreateTimer();
        if (_timer != null)
        {
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (sender, e) =>
            {
                if (_remainingTimeSpan.TotalSeconds > 0)
                {
                    _remainingTimeSpan = _remainingTimeSpan.Subtract(TimeSpan.FromSeconds(1));
                    UpdateTimeDisplay();
                    UpdateProgress();
                    CheckAndAwardCoins(); // Canlı coin kazanımı kontrolü
                }
                else
                {
                    ExecuteStop();
                    OnSessionCompleted();
                }
            };
            _timer.Start();
        }

        ((Command)StartCommand).ChangeCanExecute();
        ((Command)StopCommand).ChangeCanExecute();
    }

    private void CheckAndAwardCoins()
    {
        // Geçen toplam süreyi hesapla
        var elapsedTime = _originalTime - _remainingTimeSpan;
        var elapsedMinutes = (int)elapsedTime.TotalMinutes;
        
        // Her tam dakika tamamlandığında coin ver
        if (elapsedMinutes > _lastCoinMinute)
        {
            int coinsToAdd = (elapsedMinutes - _lastCoinMinute) * CoinsPerMinute;
            TotalCoins += coinsToAdd;
            _lastCoinMinute = elapsedMinutes;
            
            // Play coin sound effect
            _soundService.PlayCoinSound();
        }
    }

    private void ExecuteStop()
    {
        if (!IsRunning) return;

        _timer?.Stop();
        _timer = null;

        IsRunning = false;

        ((Command)StartCommand).ChangeCanExecute();
        ((Command)StopCommand).ChangeCanExecute();
    }

    private void ExecuteReset()
    {
        ExecuteStop();
        _remainingTimeSpan = _originalTime;
        IsCompleted = false;
        CompletionMessage = string.Empty;
        UpdateTimeDisplay();
        UpdateProgress();
    }

    private void UpdateTimeDisplay()
    {
        var totalMinutes = (int)_remainingTimeSpan.TotalMinutes;
        var seconds = _remainingTimeSpan.Seconds;
        RemainingTime = $"{totalMinutes:D2}:{seconds:D2}";
    }

    private void UpdateProgress()
    {
        if (_originalTime.TotalSeconds > 0)
        {
            // Progress: tamamlanan süre / toplam süre (0.0 = başlangıç, 1.0 = tamamlandı)
            var elapsed = _originalTime.TotalSeconds - _remainingTimeSpan.TotalSeconds;
            Progress = elapsed / _originalTime.TotalSeconds;
            UpdatePlantStage();
        }
        else
        {
            Progress = 0;
            UpdatePlantStage();
        }
    }

    private void UpdatePlantStage()
    {
        // Progress değerine göre bitki evresini belirle
        if (Progress < 0.25)
        {
            // %0 - %25: Tohum (Seed)
            CurrentPlantImage = "seed.png";
            PlantStageText = "🌰 Tohum";
        }
        else if (Progress < 0.50)
        {
            // %25 - %50: Filiz (Sprout)
            CurrentPlantImage = "sprout.png";
            PlantStageText = "🌱 Filiz";
        }
        else if (Progress < 0.75)
        {
            // %50 - %75: Genç Bitki (Young Plant)
            CurrentPlantImage = "young_plant.png";
            PlantStageText = "🪴 Genç Bitki";
        }
        else
        {
            // %75 - %100: Çiçek Açmış (Full Grown)
            CurrentPlantImage = "full_grown.png";
            PlantStageText = "🌸 Çiçek Açmış";
        }
    }

    private async void OnSessionCompleted()
    {
        try
        {
            IsCompleted = true;
            
            // Son dakikanın coinlerini de ekle (eğer henüz eklenmemişse)
            CheckAndAwardCoins();
            
            int earnedCoinsInSession = (int)_originalTime.TotalMinutes * CoinsPerMinute;
            CompletionMessage = $"🎉 Tebrikler! Odaklanma tamamlandı.\n💰 Toplam Kazanç: {earnedCoinsInSession} Coin";
            
            // Play success sound
            _soundService.PlaySuccessSound();
            
            // DisplayAlert göster
            if (Application.Current?.MainPage != null)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "🎊 Congratulations!",
                    $"Focus session completed!\n\n💰 Earned This Session: {earnedCoinsInSession} Coins\n💎 Total Coins: {TotalCoins}",
                    "Awesome!");
            }
        }
        catch (Exception ex)
        {
            FileLogger.LogError("❌ OnSessionCompleted Error", ex);
        }
    }
}

