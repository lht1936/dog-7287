using ElectronicPiano.Models;

namespace ElectronicPiano.Services;

public interface IMidiService : IDisposable
{
    void PlayNote(Note note, int velocity = 100);
    void StopNote(Note note);
    void ChangeInstrument(int instrumentNumber);
    List<string> GetAvailableInstruments();
}
