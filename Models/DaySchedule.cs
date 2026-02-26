/*
public class DaySchedule
{
    public string Day { get; set; } = string.Empty; // e.g. Monday
    public List<Lesson> Lessons { get; set; } = new();
}
*/

public class DaySchedule
{
    public string Day { get; set; } = string.Empty;
    public List<Lesson> Lessons { get; set; } = new();
    public bool HasLessons => Lessons != null && Lessons.Any();

    // Получаем время начала первой подходящей пары
    public TimeSpan GetStartTime(string timeRange)
    {
        // Предполагаем формат "09:00 - 10:30" или "09:00"
        var startTimePart = timeRange.Split('-')[0].Trim();
        return TimeSpan.ParseExact(startTimePart, @"hh\:mm", null);
    }

    public TimeSpan GetEndTime(string timeRange)
    {
        // Из строки "09:00 - 10:30" берем "10:30"
        var parts = timeRange.Split('-');
        var endTimePart = parts.Length > 1 ? parts[1].Trim() : parts[0].Trim();
        return TimeSpan.ParseExact(endTimePart, @"hh\:mm", null);
    }
}