using System.Text;
using ElectronicPianoAvalonia.Models;

namespace ElectronicPianoAvalonia.Services;

public class JianpuService
{
    public string GenerateJianpu(List<RecordedNote> recordedNotes, DateTime startTime, DateTime endTime)
    {
        if (recordedNotes == null || recordedNotes.Count == 0)
        {
            return "没有录制的音符";
        }

        var sb = new StringBuilder();
        sb.AppendLine("简谱");
        sb.AppendLine("=".PadRight(40, '='));
        sb.AppendLine($"练习时间: {startTime:yyyy-MM-dd HH:mm:ss} - {endTime:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"总时长: {(endTime - startTime).TotalSeconds:F2} 秒");
        sb.AppendLine();

        var sortedNotes = recordedNotes.OrderBy(n => n.StartTime).ToList();
        
        sb.AppendLine("音符序列:");
        sb.AppendLine("-".PadRight(40, '-'));

        double lastTime = 0;
        foreach (var note in sortedNotes)
        {
            double timeFromStart = (note.StartTime - startTime).TotalSeconds;
            double timeGap = timeFromStart - lastTime;
            
            if (timeGap > 0.1)
            {
                sb.Append($" (停{timeGap:F1}s) ");
            }

            sb.Append(note.JianpuNotation);
            
            if (note.DurationSeconds > 0.3)
            {
                sb.Append($"-({note.DurationSeconds:F1}s)");
            }

            sb.Append(" ");
            lastTime = timeFromStart;
        }

        sb.AppendLine();
        sb.AppendLine();
        sb.AppendLine("详细记录:");
        sb.AppendLine("-".PadRight(40, '-'));

        foreach (var note in sortedNotes)
        {
            double timeFromStart = (note.StartTime - startTime).TotalSeconds;
            sb.AppendLine($"[{timeFromStart:F2}s] {note.JianpuNotation} (时长: {note.DurationSeconds:F2}s)");
        }

        return sb.ToString();
    }
}
