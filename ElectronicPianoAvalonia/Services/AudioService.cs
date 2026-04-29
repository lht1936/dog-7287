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
    private const double NoteDuration = 1.5;
    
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
    private readonly HashSet<string> _generatedNotes = new();
    private bool _disposed;

    public AudioService()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), "ElectronicPiano_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDirectory);
        Debug.WriteLine($"临时目录: {_tempDirectory}");
    }

    public void PlayNote(Note note)
    {
        try
        {
            string wavPath = GetOrGenerateWavFile(note);
            
            if (File.Exists(wavPath))
            {
                PlayWavFile(wavPath);
            }
            else
            {
                Debug.WriteLine($"WAV文件不存在: {wavPath}");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"播放音符失败: {ex.Message}\n{ex.StackTrace}");
        }
    }

    public void StopNote(Note note)
    {
    }

    public void SetInstrument(int instrumentType)
    {
        if (instrumentType >= 0 && instrumentType < _instrumentNames.Count)
        {
            _currentInstrument = (InstrumentType)instrumentType;
            Debug.WriteLine($"切换乐器: {_currentInstrument}");
        }
    }

    public List<string> GetAvailableInstruments()
    {
        return _instrumentNames.Keys.ToList();
    }

    private string GetOrGenerateWavFile(Note note)
    {
        string noteKey = $"{note.Name}_{_currentInstrument}";
        string filePath = Path.Combine(_tempDirectory, $"{noteKey}.wav");

        if (_generatedNotes.Contains(noteKey))
        {
            return filePath;
        }

        try
        {
            float[] samples = GenerateAudioSamples(note);
            WriteWavFile(filePath, samples);
            _generatedNotes.Add(noteKey);
            Debug.WriteLine($"生成WAV文件: {filePath}, 大小: {new FileInfo(filePath).Length} 字节");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"生成WAV文件失败: {ex.Message}\n{ex.StackTrace}");
        }

        return filePath;
    }

    private void WriteWavFile(string filePath, float[] samples)
    {
        int sampleCount = samples.Length;
        int bytesPerSample = BitsPerSample / 8;
        int dataSize = sampleCount * bytesPerSample;
        int fileSize = 36 + dataSize;

        using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
        using (var bw = new BinaryWriter(fs))
        {
            bw.Write(new byte[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F' });
            bw.Write(fileSize);
            bw.Write(new byte[] { (byte)'W', (byte)'A', (byte)'V', (byte)'E' });
            bw.Write(new byte[] { (byte)'f', (byte)'m', (byte)'t', (byte)' ' });
            bw.Write(16);
            bw.Write((short)1);
            bw.Write((short)Channels);
            bw.Write(SampleRate);
            bw.Write(SampleRate * Channels * bytesPerSample);
            bw.Write((short)(Channels * bytesPerSample));
            bw.Write((short)BitsPerSample);
            bw.Write(new byte[] { (byte)'d', (byte)'a', (byte)'t', (byte)'a' });
            bw.Write(dataSize);

            foreach (float sample in samples)
            {
                short intSample = (short)(sample * short.MaxValue);
                bw.Write(intSample);
            }
        }
    }

    private float[] GenerateAudioSamples(Note note)
    {
        int sampleCount = (int)(NoteDuration * SampleRate);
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
        int decaySamples = (int)(0.15 * SampleRate);
        int sustainStart = attackSamples + decaySamples;
        double sustainLevel = 0.6;
        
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

    private void PlayWavFile(string filePath)
    {
        try
        {
            Debug.WriteLine($"尝试播放: {filePath}");

            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = "/usr/bin/afplay",
                    Arguments = $"\"{filePath}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                var process = Process.Start(startInfo);
                if (process != null)
                {
                    process.EnableRaisingEvents = true;
                    process.Exited += (s, e) =>
                    {
                        try
                        {
                            Debug.WriteLine($"afplay 退出代码: {process.ExitCode}");
                        }
                        catch { }
                    };
                    Debug.WriteLine($"afplay 进程已启动");
                }
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = "powershell",
                    Arguments = $"-c (New-Object Media.SoundPlayer \"{filePath}\").Play()",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                Process.Start(startInfo);
            }
            else
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = "aplay",
                    Arguments = $"\"{filePath}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                Process.Start(startInfo);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"播放WAV文件失败: {ex.Message}\n{ex.StackTrace}");
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            try
            {
                if (Directory.Exists(_tempDirectory))
                {
                    Directory.Delete(_tempDirectory, true);
                    Debug.WriteLine($"清理临时目录: {_tempDirectory}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"清理临时目录失败: {ex.Message}");
            }

            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }

    ~AudioService()
    {
        Dispose();
    }
}
