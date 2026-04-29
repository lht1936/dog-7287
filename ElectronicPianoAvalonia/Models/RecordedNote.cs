namespace ElectronicPianoAvalonia.Models;

public class RecordedNote
{
    public string NoteName { get; set; } = string.Empty;
    public int MidiNoteNumber { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string JianpuNotation { get; set; } = string.Empty;
    public double DurationSeconds => EndTime.HasValue ? (EndTime.Value - StartTime).TotalSeconds : 0;
}
