namespace FocusGarden.Services;

public interface ISoundService
{
    Task PlaySound(string soundFileName);
    void PlayCoinSound();
    void PlayWaterSound();
    void PlaySuccessSound();
    void PlayPlantSound();
}
