using System.Globalization;
using Microsoft.Data.Sqlite;
using MeetingAudioAgent.Core.Domain;
using MeetingAudioAgent.Core.Meetings;

namespace MeetingAudioAgent.Core.Export;

public static class UnifiedArchiveLayout
{
    public const string DefaultRootName = "Unmute";
    public const string LegacyCleanupDirectoryName = "_旧归档待清理";
    public const string UnknownDate = "日期未知";
    private const string InvalidCharacters = "\\/:*?\"<>|";
    private const string FullWidthCharacters = "＼／：＊？＂＜＞｜";
    private const int MaximumTitleLength = 64;

    public static string DefaultRootPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), DefaultRootName);

    public static bool IsIgnoredDirectoryName(string? name) =>
        !string.IsNullOrWhiteSpace(name)
        && (name.Equals(LegacyCleanupDirectoryName, StringComparison.OrdinalIgnoreCase)
            || name.StartsWith('_'));

    public static string CleanTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return "未命名会议";

        var safe = new string(title.Select(character =>
        {
            var invalid = InvalidCharacters.IndexOf(character);
            return invalid >= 0 ? FullWidthCharacters[invalid] : char.IsControl(character) ? '_' : character;
        }).ToArray()).Trim().Trim(' ', '.');

        const string merged = "（合并录音）";
        var suffix = safe.EndsWith(merged, StringComparison.Ordinal) ? merged : "";
        if (suffix.Length > 0)
            safe = safe[..^suffix.Length].TrimEnd(' ', '.');

        var limit = MaximumTitleLength - suffix.Length;
        if (safe.Length > limit)
            safe = safe[..(char.IsHighSurrogate(safe[limit - 1]) ? limit - 1 : limit)].TrimEnd(' ', '.');

        return (safe.Length == 0 ? "未命名会议" : safe) + suffix;
    }

    public static string WeekBucket(DateOnly? day)
    {
        if (day is not { } known)
            return UnknownDate;

        var monday = known.AddDays(-(((int)known.DayOfWeek + 6) % 7));
        var sunday = monday.AddDays(Math.Min(6, DateOnly.MaxValue.DayNumber - monday.DayNumber));
        return FormattableString.Invariant($"{monday:yyyy-MM-dd}至{sunday:yyyy-MM-dd}");
    }

    public static string WeekBucket(DateTimeOffset? localStart) =>
        localStart is { } start ? WeekBucket(DateOnly.FromDateTime(start.DateTime)) : UnknownDate;

    public static string FolderStem(DateOnly? day, TimeOnly? startTime, string? title)
    {
        var safeTitle = CleanTitle(title);
        if (day is not { } known)
            return $"{UnknownDate} {safeTitle}";

        return startTime is { } time
            ? FormattableString.Invariant($"{known:yyyy-MM-dd} {time:HH-mm} {safeTitle}")
            : FormattableString.Invariant($"{known:yyyy-MM-dd} {safeTitle}");
    }

    public static string FolderStem(DateTimeOffset? localStart, string? title) =>
        localStart is { } start
            ? FolderStem(DateOnly.FromDateTime(start.DateTime), TimeOnly.FromDateTime(start.DateTime), title)
            : FolderStem(null, null, title);

    internal static string TranscriptStem(DateTimeOffset? start, string title, string indexPath, Guid id, TranscriptDocument doc)
    {
        if (start is not { } local) return FolderStem(start, title);
        return TimedFolderStem(DateOnly.FromDateTime(local.DateTime), TimeOnly.FromDateTime(local.DateTime),
            title, indexPath, id, doc.Recording.DurationMs);
    }

    internal static string TimedFolderStem(DateOnly? day, TimeOnly? start, string title, string indexPath, Guid id, long? durationMs)
    {
        var stem = FolderStem(day, start, title);
        if (day is not { } date || start is not { } time) return stem;
        var from = date.ToDateTime(time);
        DateTime? end = null;
        var database = Path.Combine(Path.GetDirectoryName(indexPath)!, "meetings.db");
        if (File.Exists(database))
        {
            using var connection = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = database, Mode = SqliteOpenMode.ReadOnly }.ToString());
            connection.Open();
            using var query = connection.CreateCommand();
            query.CommandText = "SELECT json_extract(payload,'$.StartUtc'),json_extract(payload,'$.EndUtc'),json_extract(payload,'$.Source.TimeZoneId') FROM meetings WHERE id=$id";
            query.Parameters.AddWithValue("$id", id.ToString());
            using var row = query.ExecuteReader();
            if (row.Read() && !row.IsDBNull(0) && !row.IsDBNull(2)
                && DateTimeOffset.TryParse(row.GetString(0), CultureInfo.InvariantCulture, DateTimeStyles.None, out var instant))
            {
                DateTimeOffset? stop = null;
                if (!row.IsDBNull(1) && DateTimeOffset.TryParse(row.GetString(1), CultureInfo.InvariantCulture, DateTimeStyles.None, out var recorded))
                {
                    if (recorded < instant) return stem;
                    stop = recorded;
                }
                else if (durationMs is > 0) stop = MeetingTime.AtOffset(instant, durationMs, row.GetString(2));
                if (stop is { } until) end = TimeZoneInfo.ConvertTime(until, MeetingTime.GetTimeZone(row.GetString(2))).DateTime;
            }
        }
        if (end is null && durationMs is > 0 && durationMs <= (DateTime.MaxValue.Ticks-from.Ticks)/TimeSpan.TicksPerMillisecond)
            end = from.AddTicks(durationMs.Value * TimeSpan.TicksPerMillisecond);
        if (end is not { } to) return stem;
        var format = to.Date == from.Date ? "HH-mm" : "yyyy-MM-dd HH-mm";
        return stem.Insert("yyyy-MM-dd HH-mm".Length, "~" + to.ToString(format, CultureInfo.InvariantCulture));
    }

    public static string FilePrefix(DateOnly? day, string? title)
    {
        var safeTitle = CleanTitle(title);
        return day is { } known
            ? FormattableString.Invariant($"{known:yyyy-MM-dd}_{safeTitle}")
            : safeTitle;
    }

    public static string FilePrefix(DateTimeOffset? localStart, string? title) =>
        FilePrefix(localStart is { } start ? DateOnly.FromDateTime(start.DateTime) : null, title);

    public static string RawAudioFileName(DateOnly? day, string? title, string extension, int? segmentIndex = null)
    {
        var ext = string.IsNullOrWhiteSpace(extension) ? ".mp3" : extension.StartsWith('.') ? extension : "." + extension;
        var prefix = FilePrefix(day, title);
        return segmentIndex is { } index
            ? FormattableString.Invariant($"{prefix}_原始录音-{index:00}{ext}")
            : $"{prefix}_原始录音{ext}";
    }

    public static string RawAudioFileName(DateTimeOffset? localStart, string? title, string extension, int? segmentIndex = null) =>
        RawAudioFileName(localStart is { } start ? DateOnly.FromDateTime(start.DateTime) : null, title, extension, segmentIndex);

    public static string TranscriptFileName(DateOnly? day, string? title) =>
        $"{FilePrefix(day, title)}_转写稿.md";

    public static string TranscriptFileName(DateTimeOffset? localStart, string? title) =>
        $"{FilePrefix(localStart, title)}_转写稿.md";

    public static string MinutesFileName(DateOnly? day, string? title) =>
        $"{FilePrefix(day, title)}_会议纪要.html";
}
