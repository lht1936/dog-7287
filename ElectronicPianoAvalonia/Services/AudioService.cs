using System.IO;
using System.Runtime.InteropServices;
using System.Diagnostics;
using ElectronicPianoAvalonia.Models;

namespace ElectronicPianoAvalonia.Services;

public enum InstrumentType
{
    Piano,
    Organ,
    Guitar,
    Violin,
    Flute,
    Synth
}

public class AudioService : IAudioService
{
    private const int SampleRate = 44100;
    private const int Channels = 1;
    private const int BitsPerSample = 16;
    
    private readonly Dictionary<string, string> _instrumentNames = new()
    {
        { "钢琴", "Piano" },
        { "风琴", "Organ" },
        { "吉他", "Guitar" },
        { "小提琴", "Violin" },
        { "长笛", "Flute" },
        { "合成器", "Synth" }
    };

    private InstrumentType _currentInstrument = InstrumentType.Piano;
    private readonly string _tempDirectory;
    private readonly Dictionary<int, Process> _playingProcesses = new();
    private bool _disposed;

    public AudioService()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), "ElectronicPiano");
        Directory.CreateDirectory(_tempDirectory);
    }

    public void PlayNote(Note note)
    {
        try
        {
            string wavPath = GenerateWavFile(note);
            
            if (File.Exists(wavPath))
            {
                PlayWavFile(wavPath, note.MidiNoteNumber);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"播放音符失败: {ex.Message}");
        }
    }

    public void StopNote(Note note)
    {
        if (_playingProcesses.TryGetValue(note.MidiNoteNumber, out var process))
        {
            try
            {
                if (!process.HasExited)
                {
                    process.Kill();
                }
            }
            catch { }
            _playingProcesses.Remove(note.MidiNoteNumber);
        }
    }

    public void SetInstrument(int instrumentType)
    {
        if (instrumentType >= 0 && instrumentType < _instrumentNames.Count)
        {
            _currentInstrument = (InstrumentType)instrumentType;
        }
    }

    public List<string> GetAvailableInstruments()
    {
        return _instrumentNames.Keys.ToList();
    }

    private string GenerateWavFile(Note note)
    {
        string fileName = $"{note.Name}_{_currentInstrument}.wav";
        string filePath = Path.Combine(_tempDirectory, fileName);

        if (File.Exists(filePath))
        {
            return filePath;
        }

        float[] samples = GenerateAudioSamples(note);
        
        using (var fs = new FileStream(filePath, FileMode.Create))
        using (var bw = new BinaryWriter(fs))
        {
            int dataSize = samples.Length * BitsPerSample / 8;
            int fileSize = 36 + dataSize;

            bw.Write(new char[] { 'R', 'I', 'F', 'F' });
            bw.Write(fileSize);
            bw.Write(new char[] { 'W', 'A', 'V', 'E' });
            bw.Write(new char[] { 'f', 'm', 't', ' ' });
            bw.Write(16);
            bw.Write((short)1);
            bw.Write((short)Channels);
            bw.Write(SampleRate);
            bw.Write(SampleRate * Channels * BitsPerSample / 8);
            bw.Write((short)(Channels * BitsPerSample / 8));
            bw.Write((short)BitsPerSample);
            bw.Write(new char[] { 'd', 'a', 't', 'a' });
            bw.Write(dataSize);

            foreach (float sample in samples)
            {
                short intSample = (short)(sample * short.MaxValue);
                bw.Write(intSample);
            }
        }

        return filePath;
    }

    private float[] GenerateAudioSamples(Note note)
    {
        double duration = 2.0;
        int sampleCount = (int)(duration * SampleRate);
        float[] samples = new float[sampleCount];

        double frequency = note.Frequency;
        
        switch (_currentInstrument)
        {
            case InstrumentType.Piano:
                GeneratePianoSound(samples, frequency, sampleCount);
                break;
            case InstrumentType.Organ:
                GenerateOrganSound(samples, frequency, sampleCount);
                break;
            case InstrumentType.Guitar:
                GenerateGuitarSound(samples, frequency, sampleCount);
                break;
            case InstrumentType.Violin:
                GenerateViolinSound(samples, frequency, sampleCount);
                break;
            case InstrumentType.Flute:
                GenerateFluteSound(samples, frequency, sampleCount);
                break;
            case InstrumentType.Synth:
                GenerateSynthSound(samples, frequency, sampleCount);
                break;
        }

        ApplyEnvelope(samples, sampleCount);

        return samples;
    }

    private void GeneratePianoSound(float[] samples, double frequency, int sampleCount)
    {
        for (int i = 0; i < sampleCount; i++)
        {
            double t = (double)i / SampleRate;
            double sample = 0;
            
            sample += Math.Sin(2 * Math.PI * frequency * t);
            sample += 0.5 * Math.Sin(2 * Math.PI * frequency * 2 * t);
            sample += 0.25 * Math.Sin(2 * Math.PI * frequency * 3 * t);
            sample += 0.125 * Math.Sin(2 * Math.PI * frequency * 4 * t);
            
            samples[i] = (float)(sample * 0.3);
        }
    }

    private void GenerateOrganSound(float[] samples, double frequency, int sampleCount)
    {
        for (int i = 0; i < sampleCount; i++)
        {
            double t = (double)i / SampleRate;
            double sample = 0;
            
            sample += Math.Sin(2 * Math.PI * frequency * t);
            sample += 0.8 * Math.Sin(2 * Math.PI * frequency * 2 * t);
            sample += 0.6 * Math.Sin(2 * Math.PI * frequency * 3 * t);
            sample += 0.4 * Math.Sin(2 * Math.PI * frequency * 4 * t);
            
            samples[i] = (float)(sample * 0.25);
        }
    }

    private void GenerateGuitarSound(float[] samples, double frequency, int sampleCount)
    {
        Random rand = new Random((int)frequency);
        
        for (int i = 0; i < sampleCount; i++)
        {
            double t = (double)i / SampleRate;
            double sample = 0;
            
            if (i < 1000)
            {
                sample += (rand.NextDouble() * 2 - 1) * (1 - (double)i / 1000);
            }
            
            sample += Math.Sin(2 * Math.PI * frequency * t);
            sample += 0.7 * Math.Sin(2 * Math.PI * frequency * 2 * t);
            sample += 0.3 * Math.Sin(2 * Math.PI * frequency * 3 * t);
            
            samples[i] = (float)(sample * 0.3);
        }
    }

    private void GenerateViolinSound(float[] samples, double frequency, int sampleCount)
    {
        for (int i = 0; i < sampleCount; i++)
        {
            double t = (double)i / SampleRate;
            double sample = 0;
            
            double vibrato = 1 + 0.01 * Math.Sin(2 * Math.PI * 5 * t);
            double freq = frequency * vibrato;
            
            sample += Math.Sin(2 * Math.PI * freq * t);
            sample += 0.9 * Math.Sin(2 * Math.PI * freq * 2 * t);
            sample += 0.5 * Math.Sin(2 * Math.PI * freq * 3 * t);
            sample += 0.3 * Math.Sin(2 * Math.PI * freq * 4 * t);
            
            samples[i] = (float)(sample * 0.2);
        }
    }

    private void GenerateFluteSound(float[] samples, double frequency, int sampleCount)
    {
        for (int i = 0; i < sampleCount; i++)
        {
            double t = (double)i / SampleRate;
            double sample = 0;
            
            sample += Math.Sin(2 * Math.PI * frequency * t);
            sample += 0.1 * Math.Sin(2 * Math.PI * frequency * 2 * t);
            sample += 0.05 * Math.Sin(2 * Math.PI * frequency * 3 * t);
            
            sample += 0.02 * Math.Sin(2 * Math.PI * frequency * t + Math.Sin(2 * Math.PI * 6 * t));
            
            samples[i] = (float)(sample * 0.4);
        }
    }

    private void GenerateSynthSound(float[] samples, double frequency, int sampleCount)
    {
        for (int i = 0; i < sampleCount; i++)
        {
            double t = (double)i / SampleRate;
            double sample = 0;
            
            double sawtooth = 2 * (t * frequency - Math.Floor(t * frequency + 0.5));
            sample += sawtooth * 0.3;
            
            sample += 0.5 * Math.Sin(2 * Math.PI * frequency * t);
            sample += 0.3 * Math.Sin(2 * Math.PI * frequency * 2 * t);
            
            samples[i] = (float)(sample * 0.3);
        }
    }

    private void ApplyEnvelope(float[] samples, int sampleCount)
    {
        int attackSamples = (int)(0.05 * SampleRate);
        int decaySamples = (int)(0.2 * SampleRate);
        int sustainStart = attackSamples + decaySamples;
        double sustainLevel = 0.7;
        
        for (int i = 0; i < sampleCount; i++)
        {
            double envelope = 1.0;
            
            if (i < attackSamples)
            {
                envelope = (double)i / attackSamples;
            }
            else if (i < sustainStart)
            {
                envelope = 1.0 - (1.0 - sustainLevel) * (double)(i - attackSamples) / decaySamples;
            }
            else
            {
                double releaseRatio = (double)(sampleCount - i) / (sampleCount - sustainStart);
                envelope = sustainLevel * Math.Pow(releaseRatio, 0.5);
            }
            
            samples[i] *= (float)envelope;
        }
    }

    private void PlayWavFile(string filePath, int midiNoteNumber)
    {
        try
        {
            if (_playingProcesses.TryGetValue(midiNoteNumber, out var existingProcess))
            {
                try
                {
                    if (!existingProcess.HasExited)
                    {
                        existingProcess.Kill();
                    }
                }
                catch { }
                _playingProcesses.Remove(midiNoteNumber);
            }

            ProcessStartInfo startInfo;
            
            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                startInfo = new ProcessStartInfo
                {
                    FileName = "afplay",
                    Arguments = $"\"{filePath}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                startInfo = new ProcessStartInfo
                {
                    FileName = "powershell",
                    Arguments = $"-c (New-Object Media.SoundPlayer \"{filePath}\").PlaySync()",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
            }
            else
            {
                startInfo = new ProcessStartInfo
                {
                    FileName = "aplay",
                    Arguments = $"\"{filePath}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
            }

            var process = Process.Start(startInfo);
            if (process != null)
            {
                _playingProcesses[midiNoteNumber] = process;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"播放WAV文件失败: {ex.Message}");
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            foreach (var process in _playingProcesses.Values)
            {
                try
                {
                    if (!process.HasExited)
                    {
                        process.Kill();
                    }
                }
                catch { }
            }
            _playingProcesses.Clear();

            try
            {
                if (Directory.Exists(_tempDirectory))
                {
                    Directory.Delete(_tempDirectory, true);
                }
            }
            catch { }

            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }

    ~AudioService()
    {
        Dispose();
    }
}
