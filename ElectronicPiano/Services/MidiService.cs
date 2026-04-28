using System.Runtime.InteropServices;
using ElectronicPiano.Models;

namespace ElectronicPiano.Services;

public class MidiService : IMidiService
{
    private IntPtr _midiOutHandle = IntPtr.Zero;
    private bool _disposed = false;
    private int _currentInstrument = 0;

    private static readonly List<string> Instruments = new()
    {
        "钢琴", "明亮钢琴", "电钢琴", "羽管键琴", "击弦古钢琴",
        "风琴", "手风琴", "口琴", "尼龙吉他", "钢弦吉他",
        "爵士吉他", "电吉他", "小提琴", "中提琴", "大提琴",
        "长笛", "短笛", "单簧管", "双簧管", "萨克斯管"
    };

    [DllImport("winmm.dll")]
    private static extern int midiOutOpen(out IntPtr lphMidiOut, int uDeviceID, IntPtr dwCallback, IntPtr dwCallbackInstance, int dwFlags);

    [DllImport("winmm.dll")]
    private static extern int midiOutClose(IntPtr hMidiOut);

    [DllImport("winmm.dll")]
    private static extern int midiOutShortMsg(IntPtr hMidiOut, int dwMsg);

    public MidiService()
    {
        int result = midiOutOpen(out _midiOutHandle, 0, IntPtr.Zero, IntPtr.Zero, 0);
        if (result != 0)
        {
            throw new InvalidOperationException("无法打开MIDI输出设备");
        }
    }

    public void PlayNote(Note note, int velocity = 100)
    {
        if (_midiOutHandle == IntPtr.Zero) return;
        
        int noteOn = 0x90 | (note.MidiNoteNumber << 8) | (velocity << 16);
        midiOutShortMsg(_midiOutHandle, noteOn);
    }

    public void StopNote(Note note)
    {
        if (_midiOutHandle == IntPtr.Zero) return;
        
        int noteOff = 0x80 | (note.MidiNoteNumber << 8) | (0 << 16);
        midiOutShortMsg(_midiOutHandle, noteOff);
    }

    public void ChangeInstrument(int instrumentNumber)
    {
        if (_midiOutHandle == IntPtr.Zero) return;
        
        _currentInstrument = instrumentNumber;
        int programChange = 0xC0 | (instrumentNumber << 8);
        midiOutShortMsg(_midiOutHandle, programChange);
    }

    public List<string> GetAvailableInstruments()
    {
        return Instruments;
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            if (_midiOutHandle != IntPtr.Zero)
            {
                midiOutClose(_midiOutHandle);
                _midiOutHandle = IntPtr.Zero;
            }
            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }

    ~MidiService()
    {
        Dispose();
    }
}
