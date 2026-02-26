/*
public class GroupSchedule
{
    public string Group { get; set; } = string.Empty; // e.g. "9A"
    public List<DaySchedule> Days { get; set; } = new();

}
*/
using System;
using System.Collections.Generic;
using System.Linq;

namespace ScheduleBot.Models;

public class GroupSchedule
{
    public string Group { get; set; } = string.Empty;
    public List<DaySchedule> Days { get; set; } = new();

    /// <summary>
    /// Метод для поиска расписания на конкретный день недели.
    /// </summary>
    public DaySchedule? GetDay(string dayName)
    {
        // Ищем день в списке Days, игнорируя регистр букв (Monday == monday)
        return Days?.FirstOrDefault(d =>
            string.Equals(d.Day, dayName, StringComparison.OrdinalIgnoreCase));
    }
}
