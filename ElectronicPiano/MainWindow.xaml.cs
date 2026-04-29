using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using ElectronicPiano.Models;
using ElectronicPiano.Services;

namespace ElectronicPiano;

public partial class MainWindow : Window
{
    private IMidiService? _midiService;
    private JianpuService? _jianpuService;
    private List<Note> _whiteKeys = new();
    private List<Note> _blackKeys = new();
    private Dictionary<Rectangle, Note> _keyNoteMap = new();
    private Dictionary<int, RecordedNote> _activeNotes = new();
    
    private bool _isRecording = false;
    private DateTime _recordingStartTime;
    private DateTime _recordingEndTime;
    private List<RecordedNote> _recordedNotes = new();

    private const double WhiteKeyWidth = 60;
    private const double WhiteKeyHeight = 200;
    private const double BlackKeyWidth = 36;
    private const double BlackKeyHeight = 120;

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

    public MainWindow()
    {
        InitializeComponent();
        InitializeServices();
        InitializePianoKeys();
        LoadInstruments();
        
        this.SizeChanged += MainWindow_SizeChanged;
        this.Closing += MainWindow_Closing;
    }

    private void InitializeServices()
    {
        try
        {
            _midiService = new MidiService();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"无法初始化MIDI服务: {ex.Message}\n将使用模拟模式。", "警告", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        
        _jianpuService = new JianpuService();
    }

    private void InitializePianoKeys()
    {
        _whiteKeys = new List<Note>
        {
            new() { Name = "C4", MidiNoteNumber = 60, IsBlackKey = false, JianpuNotation = "1" },
            new() { Name = "D4", MidiNoteNumber = 62, IsBlackKey = false, JianpuNotation = "2" },
            new() { Name = "E4", MidiNoteNumber = 64, IsBlackKey = false, JianpuNotation = "3" },
            new() { Name = "F4", MidiNoteNumber = 65, IsBlackKey = false, JianpuNotation = "4" },
            new() { Name = "G4", MidiNoteNumber = 67, IsBlackKey = false, JianpuNotation = "5" },
            new() { Name = "A4", MidiNoteNumber = 69, IsBlackKey = false, JianpuNotation = "6" },
            new() { Name = "B4", MidiNoteNumber = 71, IsBlackKey = false, JianpuNotation = "7" },
            new() { Name = "C5", MidiNoteNumber = 72, IsBlackKey = false, JianpuNotation = "1'" },
            new() { Name = "D5", MidiNoteNumber = 74, IsBlackKey = false, JianpuNotation = "2'" },
            new() { Name = "E5", MidiNoteNumber = 76, IsBlackKey = false, JianpuNotation = "3'" },
            new() { Name = "F5", MidiNoteNumber = 77, IsBlackKey = false, JianpuNotation = "4'" },
            new() { Name = "G5", MidiNoteNumber = 79, IsBlackKey = false, JianpuNotation = "5'" },
            new() { Name = "A5", MidiNoteNumber = 81, IsBlackKey = false, JianpuNotation = "6'" },
            new() { Name = "B5", MidiNoteNumber = 83, IsBlackKey = false, JianpuNotation = "7'" }
        };

        _blackKeys = new List<Note>
        {
            new() { Name = "C#4", MidiNoteNumber = 61, IsBlackKey = true, JianpuNotation = "#1" },
            new() { Name = "D#4", MidiNoteNumber = 63, IsBlackKey = true, JianpuNotation = "#2" },
            new() { Name = "F#4", MidiNoteNumber = 66, IsBlackKey = true, JianpuNotation = "#4" },
            new() { Name = "G#4", MidiNoteNumber = 68, IsBlackKey = true, JianpuNotation = "#5" },
            new() { Name = "A#4", MidiNoteNumber = 70, IsBlackKey = true, JianpuNotation = "#6" },
            new() { Name = "C#5", MidiNoteNumber = 73, IsBlackKey = true, JianpuNotation = "#1'" },
            new() { Name = "D#5", MidiNoteNumber = 75, IsBlackKey = true, JianpuNotation = "#2'" },
            new() { Name = "F#5", MidiNoteNumber = 78, IsBlackKey = true, JianpuNotation = "#4'" },
            new() { Name = "G#5", MidiNoteNumber = 80, IsBlackKey = true, JianpuNotation = "#5'" },
            new() { Name = "A#5", MidiNoteNumber = 82, IsBlackKey = true, JianpuNotation = "#6'" }
        };

        DrawPianoKeys();
    }

    private void DrawPianoKeys()
    {
        PianoCanvas.Children.Clear();
        _keyNoteMap.Clear();

        double canvasWidth = PianoCanvas.ActualWidth > 0 ? PianoCanvas.ActualWidth : 900;
        double canvasHeight = PianoCanvas.ActualHeight > 0 ? PianoCanvas.ActualHeight : 250;
        
        double totalWhiteWidth = _whiteKeys.Count * WhiteKeyWidth;
        double scaleX = Math.Min(1, (canvasWidth - 40) / totalWhiteWidth);
        double scaleY = Math.Min(1, (canvasHeight - 20) / WhiteKeyHeight);

        double offsetX = (canvasWidth - _whiteKeys.Count * WhiteKeyWidth * scaleX) / 2;
        double offsetY = 10;

        for (int i = 0; i < _whiteKeys.Count; i++)
        {
            var key = _whiteKeys[i];
            double x = offsetX + i * WhiteKeyWidth * scaleX;
            
            var rect = new Rectangle
            {
                Width = WhiteKeyWidth * scaleX,
                Height = WhiteKeyHeight * scaleY,
                Fill = Brushes.White,
                Stroke = Brushes.Black,
                StrokeThickness = 1,
                RadiusX = 3,
                RadiusY = 3,
                Tag = key
            };

            Canvas.SetLeft(rect, x);
            Canvas.SetTop(rect, offsetY);
            
            rect.MouseLeftButtonDown += Key_MouseLeftButtonDown;
            rect.MouseLeftButtonUp += Key_MouseLeftButtonUp;
            rect.MouseLeave += Key_MouseLeave;

            PianoCanvas.Children.Add(rect);
            _keyNoteMap[rect] = key;

            var label = new TextBlock
            {
                Text = key.JianpuNotation,
                Foreground = Brushes.Gray,
                FontSize = 12,
                FontWeight = FontWeights.Bold
            };
            
            Canvas.SetLeft(label, x + rect.Width / 2 - 10);
            Canvas.SetTop(label, offsetY + rect.Height - 25);
            PianoCanvas.Children.Add(label);
        }

        int[] blackKeyPositions = { 0, 1, 3, 4, 5, 7, 8, 10, 11, 12 };
        for (int i = 0; i < _blackKeys.Count && i < blackKeyPositions.Length; i++)
        {
            var key = _blackKeys[i];
            int whiteKeyIndex = blackKeyPositions[i];
            double x = offsetX + (whiteKeyIndex + 1) * WhiteKeyWidth * scaleX - (BlackKeyWidth * scaleX) / 2;
            
            var rect = new Rectangle
            {
                Width = BlackKeyWidth * scaleX,
                Height = BlackKeyHeight * scaleY,
                Fill = Brushes.Black,
                RadiusX = 3,
                RadiusY = 3,
                Tag = key
            };

            Canvas.SetLeft(rect, x);
            Canvas.SetTop(rect, offsetY);
            Panel.SetZIndex(rect, 1);

            rect.MouseLeftButtonDown += Key_MouseLeftButtonDown;
            rect.MouseLeftButtonUp += Key_MouseLeftButtonUp;
            rect.MouseLeave += Key_MouseLeave;

            PianoCanvas.Children.Add(rect);
            _keyNoteMap[rect] = key;
        }
    }

    private void LoadInstruments()
    {
        if (_midiService != null)
        {
            var instruments = _midiService.GetAvailableInstruments();
            InstrumentComboBox.ItemsSource = instruments;
            if (instruments.Count > 0)
            {
                InstrumentComboBox.SelectedIndex = 0;
            }
        }
        else
        {
            InstrumentComboBox.ItemsSource = new[] { "模拟模式" };
            InstrumentComboBox.SelectedIndex = 0;
        }
    }

    private void Key_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Rectangle rect || !_keyNoteMap.TryGetValue(rect, out var note))
            return;

        rect.Fill = note.IsBlackKey ? Brushes.DarkSlateGray : Brushes.LightGray;
        
        _midiService?.PlayNote(note);
        
        if (_activeNotes.ContainsKey(note.MidiNoteNumber))
        {
            var existingNote = _activeNotes[note.MidiNoteNumber];
            existingNote.EndTime = DateTime.Now;
            _recordedNotes.Add(existingNote);
        }

        if (_isRecording)
        {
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

    private void Key_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Rectangle rect || !_keyNoteMap.TryGetValue(rect, out var note))
            return;

        rect.Fill = note.IsBlackKey ? Brushes.Black : Brushes.White;
        
        _midiService?.StopNote(note);

        if (_isRecording && _activeNotes.TryGetValue(note.MidiNoteNumber, out var recordedNote))
        {
            recordedNote.EndTime = DateTime.Now;
            _recordedNotes.Add(recordedNote);
            _activeNotes.Remove(note.MidiNoteNumber);
        }
    }

    private void Key_MouseLeave(object sender, MouseEventArgs e)
    {
        if (sender is not Rectangle rect || !_keyNoteMap.TryGetValue(rect, out var note))
            return;

        if (Mouse.LeftButton == MouseButtonState.Pressed)
        {
            rect.Fill = note.IsBlackKey ? Brushes.Black : Brushes.White;
            _midiService?.StopNote(note);

            if (_isRecording && _activeNotes.TryGetValue(note.MidiNoteNumber, out var recordedNote))
            {
                recordedNote.EndTime = DateTime.Now;
                _recordedNotes.Add(recordedNote);
                _activeNotes.Remove(note.MidiNoteNumber);
            }
        }
    }

    private void InstrumentComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_midiService != null && InstrumentComboBox.SelectedIndex >= 0)
        {
            _midiService.ChangeInstrument(InstrumentComboBox.SelectedIndex);
        }
    }

    private void StartPracticeButton_Click(object sender, RoutedEventArgs e)
    {
        _isRecording = true;
        _recordingStartTime = DateTime.Now;
        _recordedNotes.Clear();
        _activeNotes.Clear();

        StartPracticeButton.IsEnabled = false;
        StopPracticeButton.IsEnabled = true;
        StatusLabel.Content = "正在录音...";
        StatusLabel.Foreground = Brushes.Red;
        JianpuTextBox.Clear();
    }

    private void StopPracticeButton_Click(object sender, RoutedEventArgs e)
    {
        _isRecording = false;
        _recordingEndTime = DateTime.Now;

        foreach (var activeNote in _activeNotes.Values)
        {
            activeNote.EndTime = DateTime.Now;
            _recordedNotes.Add(activeNote);
        }
        _activeNotes.Clear();

        StartPracticeButton.IsEnabled = true;
        StopPracticeButton.IsEnabled = false;
        StatusLabel.Content = "已停止";
        StatusLabel.Foreground = Brushes.Green;

        GenerateJianpu();
    }

    private void GenerateJianpu()
    {
        if (_jianpuService != null)
        {
            var jianpu = _jianpuService.GenerateJianpu(_recordedNotes, _recordingStartTime, _recordingEndTime);
            JianpuTextBox.Text = jianpu;
        }
    }

    private void MainWindow_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        DrawPianoKeys();
    }

    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        _midiService?.Dispose();
    }
}
