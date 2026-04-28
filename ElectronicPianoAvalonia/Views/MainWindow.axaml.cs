using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Media;
using ElectronicPianoAvalonia.Models;
using ElectronicPianoAvalonia.ViewModels;

namespace ElectronicPianoAvalonia.Views;

public partial class MainWindow : Window
{
    private const double WhiteKeyWidth = 60;
    private const double WhiteKeyHeight = 200;
    private const double BlackKeyWidth = 36;
    private const double BlackKeyHeight = 120;

    private MainWindowViewModel? _viewModel;
    private readonly Dictionary<Control, Note> _keyNoteMap = new();
    private readonly List<Control> _keyControls = new();

    public MainWindow()
    {
        InitializeComponent();
        this.SizeChanged += MainWindow_SizeChanged;
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        _viewModel = DataContext as MainWindowViewModel;
        DrawPianoKeys();
    }

    private void MainWindow_SizeChanged(object? sender, SizeChangedEventArgs e)
    {
        DrawPianoKeys();
    }

    private void DrawPianoKeys()
    {
        if (_viewModel == null || PianoCanvas == null) return;

        foreach (var control in _keyControls)
        {
            PianoCanvas.Children.Remove(control);
        }
        _keyControls.Clear();
        _keyNoteMap.Clear();

        double canvasWidth = PianoCanvas.Bounds.Width > 0 ? PianoCanvas.Bounds.Width : 900;
        double canvasHeight = PianoCanvas.Bounds.Height > 0 ? PianoCanvas.Bounds.Height : 220;

        var whiteKeys = _viewModel.WhiteKeys;
        var blackKeys = _viewModel.BlackKeys;

        if (whiteKeys.Count == 0) return;

        double totalWhiteWidth = whiteKeys.Count * WhiteKeyWidth;
        double scaleX = System.Math.Min(1, (canvasWidth - 40) / totalWhiteWidth);
        double scaleY = System.Math.Min(1, (canvasHeight - 20) / WhiteKeyHeight);

        double offsetX = (canvasWidth - whiteKeys.Count * WhiteKeyWidth * scaleX) / 2;
        double offsetY = 10;

        for (int i = 0; i < whiteKeys.Count; i++)
        {
            var key = whiteKeys[i];
            double x = offsetX + i * WhiteKeyWidth * scaleX;

            var border = new Border
            {
                Width = WhiteKeyWidth * scaleX,
                Height = WhiteKeyHeight * scaleY,
                Background = Brushes.White,
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(3),
                Tag = key
            };

            Canvas.SetLeft(border, x);
            Canvas.SetTop(border, offsetY);

            border.PointerPressed += Key_PointerPressed;
            border.PointerReleased += Key_PointerReleased;
            border.PointerCaptureLost += Key_PointerCaptureLost;

            PianoCanvas.Children.Add(border);
            _keyControls.Add(border);
            _keyNoteMap[border] = key;

            var label = new TextBlock
            {
                Text = key.JianpuNotation,
                Foreground = Brushes.Gray,
                FontSize = 12,
                FontWeight = FontWeight.Bold
            };

            Canvas.SetLeft(label, x + border.Width / 2 - 10);
            Canvas.SetTop(label, offsetY + border.Height - 25);

            PianoCanvas.Children.Add(label);
            _keyControls.Add(label);
        }

        int[] blackKeyPositions = { 0, 1, 3, 4, 5, 7, 8, 10, 11, 12 };
        for (int i = 0; i < blackKeys.Count && i < blackKeyPositions.Length; i++)
        {
            var key = blackKeys[i];
            int whiteKeyIndex = blackKeyPositions[i];
            
            if (whiteKeyIndex >= whiteKeys.Count) continue;

            double x = offsetX + (whiteKeyIndex + 1) * WhiteKeyWidth * scaleX - (BlackKeyWidth * scaleX) / 2;

            var border = new Border
            {
                Width = BlackKeyWidth * scaleX,
                Height = BlackKeyHeight * scaleY,
                Background = Brushes.Black,
                CornerRadius = new CornerRadius(3),
                Tag = key,
                ZIndex = 1
            };

            Canvas.SetLeft(border, x);
            Canvas.SetTop(border, offsetY);

            border.PointerPressed += Key_PointerPressed;
            border.PointerReleased += Key_PointerReleased;
            border.PointerCaptureLost += Key_PointerCaptureLost;

            PianoCanvas.Children.Add(border);
            _keyControls.Add(border);
            _keyNoteMap[border] = key;
        }
    }

    private void Key_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Control control || !_keyNoteMap.TryGetValue(control, out var note))
            return;

        if (control is Border border)
        {
            border.Background = note.IsBlackKey ? Brushes.DarkSlateGray : Brushes.LightGray;
        }

        _viewModel?.NotePressedCommand.Execute(note);
        e.Pointer.Capture(control);
    }

    private void Key_PointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (sender is not Control control || !_keyNoteMap.TryGetValue(control, out var note))
            return;

        if (control is Border border)
        {
            border.Background = note.IsBlackKey ? Brushes.Black : Brushes.White;
        }

        _viewModel?.NoteReleasedCommand.Execute(note);
        e.Pointer.Capture(null);
    }

    private void Key_PointerCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        if (sender is not Control control || !_keyNoteMap.TryGetValue(control, out var note))
            return;

        if (control is Border border)
        {
            border.Background = note.IsBlackKey ? Brushes.Black : Brushes.White;
        }

        _viewModel?.NoteReleasedCommand.Execute(note);
    }
}
