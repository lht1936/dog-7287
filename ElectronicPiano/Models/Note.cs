namespace ElectronicPiano.Models;

public class Note
{
    public string Name { get; set; } = string.Empty;
    public int MidiNoteNumber { get; set; }
    public bool IsBlackKey { get; set; }
    public double Position { get; set; }
    public string JianpuNotation { get; set; } = string.Empty;
}
