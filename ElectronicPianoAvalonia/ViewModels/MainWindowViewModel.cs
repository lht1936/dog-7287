using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ElectronicPianoAvalonia.Models;
using ElectronicPianoAvalonia.Services;

namespace ElectronicPianoAvalonia.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IAudioService _audioService;
    private readonly JianpuService _jianpuService;
    private readonly List<Note> _whiteKeys;
    private readonly List<Note> _blackKeys;
    private readonly Dictionary<int, Note> _noteLookup;
    private readonly Dictionary<int, RecordedNote> _activeNotes = new();
    private List<RecordedNote> _recordedNotes = new();
    private DateTime _recordingStartTime;
    private DateTime _recordingEndTime;

    [ObservableProperty]
    private bool _isRecording;

    [ObservableProperty]
    private string _statusText = "准备就绪";

    [ObservableProperty]
    private string _jianpuText = string.Empty;

    [ObservableProperty]
    private int _selectedInstrumentIndex;

    [ObservableProperty]
    private bool _canStartPractice = true;

    [ObservableProperty]
    private bool _canStopPractice;

    public ObservableCollection<string> Instruments { get; } = new();
    public ObservableCollection<Note> WhiteKeys { get; } = new();
    public ObservableCollection<Note> BlackKeys { get; } = new();

    private static readonly Dictionary<int, string> MidiToJianpu = new()
    {
        { 60, "1" }, { 62, "2" }, { 64, "3" }, { 65, "4" },
        { 67, "5" }, { 69, "6" }, { 71, "7" },
        { 72, "1'" }, { 74, "2'" }, { 76, "3'" }, { 77, "4'" },
        { 79, "5'" }, { 81, "6'" }, { 83, "7'" },
        { 61, "#1" }, { 63, "#2" }, { 66, "#4" },
        { 68, "#5" }, { 70, "#6" },
        { 73, "#1'" }, { 75, "#2'" }, { 78, "#4'" },
        { 80, "#5'" }, { 82, "#6'" }
    };

    public MainWindowViewModel()
    {
        _audioService = new AudioService();
        _jianpuService = new JianpuService();
        
        var instruments = _audioService.GetAvailableInstruments();
        foreach (var instrument in instruments)
        {
            Instruments.Add(instrument);
        }

        _whiteKeys = InitializeWhiteKeys();
        _blackKeys = InitializeBlackKeys();
        _noteLookup = new Dictionary<int, Note>();

        foreach (var key in _whiteKeys.Concat(_blackKeys))
        {
            _noteLookup[key.MidiNoteNumber] = key;
            if (key.IsBlackKey)
                BlackKeys.Add(key);
            else
                WhiteKeys.Add(key);
        }
    }

    private List<Note> InitializeWhiteKeys()
    {
        return new List<Note>
        {
            new() { Name = "C4", MidiNoteNumber = 60, Frequency = 261.63, IsBlackKey = false, JianpuNotation = "1", Octave = 4 },
            new() { Name = "D4", MidiNoteNumber = 62, Frequency = 293.66, IsBlackKey = false, JianpuNotation = "2", Octave = 4 },
            new() { Name = "E4", MidiNoteNumber = 64, Frequency = 329.63, IsBlackKey = false, JianpuNotation = "3", Octave = 4 },
            new() { Name = "F4", MidiNoteNumber = 65, Frequency = 349.23, IsBlackKey = false, JianpuNotation = "4", Octave = 4 },
            new() { Name = "G4", MidiNoteNumber = 67, Frequency = 392.00, IsBlackKey = false, JianpuNotation = "5", Octave = 4 },
            new() { Name = "A4", MidiNoteNumber = 69, Frequency = 440.00, IsBlackKey = false, JianpuNotation = "6", Octave = 4 },
            new() { Name = "B4", MidiNoteNumber = 71, Frequency = 493.88, IsBlackKey = false, JianpuNotation = "7", Octave = 4 },
            new() { Name = "C5", MidiNoteNumber = 72, Frequency = 523.25, IsBlackKey = false, JianpuNotation = "1'", Octave = 5 },
            new() { Name = "D5", MidiNoteNumber = 74, Frequency = 587.33, IsBlackKey = false, JianpuNotation = "2'", Octave = 5 },
            new() { Name = "E5", MidiNoteNumber = 76, Frequency = 659.25, IsBlackKey = false, JianpuNotation = "3'", Octave = 5 },
            new() { Name = "F5", MidiNoteNumber = 77, Frequency = 698.46, IsBlackKey = false, JianpuNotation = "4'", Octave = 5 },
            new() { Name = "G5", MidiNoteNumber = 79, Frequency = 783.99, IsBlackKey = false, JianpuNotation = "5'", Octave = 5 },
            new() { Name = "A5", MidiNoteNumber = 81, Frequency = 880.00, IsBlackKey = false, JianpuNotation = "6'", Octave = 5 },
            new() { Name = "B5", MidiNoteNumber = 83, Frequency = 987.77, IsBlackKey = false, JianpuNotation = "7'", Octave = 5 }
        };
    }

    private List<Note> InitializeBlackKeys()
    {
        return new List<Note>
        {
            new() { Name = "C#4", MidiNoteNumber = 61, Frequency = 277.18, IsBlackKey = true, JianpuNotation = "#1", Octave = 4 },
            new() { Name = "D#4", MidiNoteNumber = 63, Frequency = 311.13, IsBlackKey = true, JianpuNotation = "#2", Octave = 4 },
            new() { Name = "F#4", MidiNoteNumber = 66, Frequency = 369.99, IsBlackKey = true, JianpuNotation = "#4", Octave = 4 },
            new() { Name = "G#4", MidiNoteNumber = 68, Frequency = 415.30, IsBlackKey = true, JianpuNotation = "#5", Octave = 4 },
            new() { Name = "A#4", MidiNoteNumber = 70, Frequency = 466.16, IsBlackKey = true, JianpuNotation = "#6", Octave = 4 },
            new() { Name = "C#5", MidiNoteNumber = 73, Frequency = 554.37, IsBlackKey = true, JianpuNotation = "#1'", Octave = 5 },
            new() { Name = "D#5", MidiNoteNumber = 75, Frequency = 622.25, IsBlackKey = true, JianpuNotation = "#2'", Octave = 5 },
            new() { Name = "F#5", MidiNoteNumber = 78, Frequency = 739.99, IsBlackKey = true, JianpuNotation = "#4'", Octave = 5 },
            new() { Name = "G#5", MidiNoteNumber = 80, Frequency = 830.61, IsBlackKey = true, JianpuNotation = "#5'", Octave = 5 },
            new() { Name = "A#5", MidiNoteNumber = 82, Frequency = 932.33, IsBlackKey = true, JianpuNotation = "#6'", Octave = 5 }
        };
    }

    [RelayCommand]
    public void NotePressed(Note note)
    {
        if (note == null) return;

        _audioService.PlayNote(note);

        if (IsRecording)
        {
            if (_activeNotes.ContainsKey(note.MidiNoteNumber))
            {
                var existingNote = _activeNotes[note.MidiNoteNumber];
                existingNote.EndTime = DateTime.Now;
                _recordedNotes.Add(existingNote);
            }

            var recordedNote = new RecordedNote
            {
                NoteName = note.Name,
                MidiNoteNumber = note.MidiNoteNumber,
                StartTime = DateTime.Now,
                JianpuNotation = note.JianpuNotation
            };
            _activeNotes[note.MidiNoteNumber] = recordedNote;
        }
    }

    [RelayCommand]
    public void NoteReleased(Note note)
    {
        if (note == null) return;

        _audioService.StopNote(note);

        if (IsRecording && _activeNotes.TryGetValue(note.MidiNoteNumber, out var recordedNote))
        {
            recordedNote.EndTime = DateTime.Now;
            _recordedNotes.Add(recordedNote);
            _activeNotes.Remove(note.MidiNoteNumber);
        }
    }

    [RelayCommand]
    public void StartPractice()
    {
        IsRecording = true;
        _recordingStartTime = DateTime.Now;
        _recordedNotes.Clear();
        _activeNotes.Clear();
        JianpuText = string.Empty;

        CanStartPractice = false;
        CanStopPractice = true;
        StatusText = "正在录音...";
    }

    [RelayCommand]
    public void StopPractice()
    {
        IsRecording = false;
        _recordingEndTime = DateTime.Now;

        foreach (var activeNote in _activeNotes.Values)
        {
            activeNote.EndTime = DateTime.Now;
            _recordedNotes.Add(activeNote);
        }
        _activeNotes.Clear();

        CanStartPractice = true;
        CanStopPractice = false;
        StatusText = "已停止";

        GenerateJianpu();
    }

    partial void OnSelectedInstrumentIndexChanged(int value)
    {
        _audioService.SetInstrument(value);
    }

    private void GenerateJianpu()
    {
        var jianpu = _jianpuService.GenerateJianpu(_recordedNotes, _recordingStartTime, _recordingEndTime);
        JianpuText = jianpu;
    }
}
