using Telegram.Bot;
using Telegram.Bot.Types;

namespace ScheduleBot.Commands;

public class TodayCommand : ICommand
{
    private readonly IScheduleRepository _repository;

    public TodayCommand(IScheduleRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(Update update, ITelegramBotClient botClient, CancellationToken ct)
    {
        var chatId = update.Message!.Chat.Id;
        var text = update.Message.Text ?? string.Empty;
        var parts = text.Split(' ', 2);

        if (parts.Length < 2)
        {
            await botClient.SendTextMessageAsync(chatId, "Использование: /today [группа]\nПример: /today 9A", cancellationToken: ct);
            return;
        }

        var groupName = parts[1].Trim();
        var schedule = _repository.Load();
        var group = schedule.Groups.FirstOrDefault(g => g.Group.Equals(groupName, StringComparison.OrdinalIgnoreCase));

        if (group == null)
        {
            await botClient.SendTextMessageAsync(chatId, $"Группа {groupName} не найдена.", cancellationToken: ct);
            return;
        }

        // Определяем текущий день недели на русском
        string dayOfWeek = DateTime.Now.DayOfWeek switch
        {
            DayOfWeek.Monday => "Monday",
            DayOfWeek.Tuesday => "Tuesday",
            DayOfWeek.Wednesday => "Wednesday",
            DayOfWeek.Thursday => "Thursday",
            DayOfWeek.Friday => "Friday",
            _ => "Weekend"
        };

        var daySchedule = group.Days.FirstOrDefault(d => d.Day.Equals(dayOfWeek, StringComparison.OrdinalIgnoreCase));

        if (daySchedule == null || daySchedule.Lessons.Count == 0)
        {
            await botClient.SendTextMessageAsync(chatId, $"На сегодня ({dayOfWeek}) расписания нет.", cancellationToken: ct);
            return;
        }

        var result = $"Расписание на сегодня ({daySchedule.Day}) для {groupName}:\n" +
                     string.Join("\n", daySchedule.Lessons.Select((l, i) => $"{i + 1}. {l.Time} — {l.Subject} ({l.Teacher})"));

        await botClient.SendTextMessageAsync(chatId, result, cancellationToken: ct);
    }
}