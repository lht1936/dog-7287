using ElectronicPianoAvalonia.Models;

namespace ElectronicPianoAvalonia.Services;

public interface IAudioService : IDisposable
{
    void PlayNote(Note note);
    void StopNote(Note note);
    void SetInstrument(int instrumentType);
    List<string> GetAvailableInstruments();
}
