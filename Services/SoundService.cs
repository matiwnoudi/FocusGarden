using System.Diagnostics;
using Plugin.Maui.Audio;

namespace FocusGarden.Services;

public class SoundService : ISoundService
{
    private readonly IAudioManager _audioManager;
    
    private readonly Dictionary<string, string> _soundPaths = new()
    {
        { "coin", "coin_sound.mp3" },
        { "water", "water_sound.mp3" },
        { "success", "success_sound.mp3" },
        { "plant", "plant_sound.mp3" }
    };

    public SoundService(IAudioManager audioManager)
    {
        _audioManager = audioManager;
    }

    public async Task PlaySound(string soundFileName)
    {
        try
        {
            Debug.WriteLine($"🔊 Playing sound: {soundFileName}");
            
            // Try to load and play audio file from Resources/Raw
            var audioStream = await FileSystem.OpenAppPackageFileAsync(soundFileName);
            var player = _audioManager.CreatePlayer(audioStream);
            
            player.Play();
        }
        catch (FileNotFoundException)
        {
            Debug.WriteLine($"⚠️ Sound file not found: {soundFileName} - Add to Resources/Raw folder");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Sound playback error: {ex.Message}");
        }
    }

    public void PlayCoinSound()
    {
        _ = PlaySound(_soundPaths["coin"]);
    }

    public void PlayWaterSound()
    {
        _ = PlaySound(_soundPaths["water"]);
    }

    public void PlaySuccessSound()
    {
        _ = PlaySound(_soundPaths["success"]);
    }

    public void PlayPlantSound()
    {
        _ = PlaySound(_soundPaths["plant"]);
    }
}
