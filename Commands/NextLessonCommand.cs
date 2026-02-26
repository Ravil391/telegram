using System.Text;
using System.Globalization;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ScheduleBot.Commands;

public class NextLessonCommand : ICommand
{
    private readonly IScheduleRepository _repository;
    public string CommandName => "/next";

    public NextLessonCommand(IScheduleRepository repository) => _repository = repository;

    public async Task ExecuteAsync(Update update, ITelegramBotClient botClient, CancellationToken ct)
    {
        var chatId = update.Message!.Chat.Id;
        var parts = update.Message.Text?.Split(' ');

        if (parts?.Length < 2)
        {
            await botClient.SendTextMessageAsync(chatId, "ℹ️ Напиши группу. Пример: <code>/next 9А</code>", parseMode: ParseMode.Html);
            return;
        }

        var groupName = parts[1];
        var schedule = _repository.Load();
        var group = schedule.Groups.FirstOrDefault(g => g.Group.Equals(groupName, StringComparison.OrdinalIgnoreCase));

        var now = DateTime.Now;
        var currentDayStr = now.ToString("dddd", CultureInfo.InvariantCulture);
        var daySchedule = group?.GetDay(currentDayStr);

        if (daySchedule == null || !daySchedule.HasLessons)
        {
            await botClient.SendTextMessageAsync(chatId, "Сегодня пар больше нет или это выходной.");
            return;
        }

        // Ищем первый урок, который начнется после текущего времени
        var nextLesson = daySchedule.Lessons
            .OrderBy(l => daySchedule.GetStartTime(l.Time))
            .FirstOrDefault(l => daySchedule.GetStartTime(l.Time) > now.TimeOfDay);

        if (nextLesson == null)
        {
            await botClient.SendTextMessageAsync(chatId, "На сегодня занятия закончились! Отдыхай. 🎉");
            return;
        }

        var timeToStart = daySchedule.GetStartTime(nextLesson.Time) - now.TimeOfDay;

        var response = new StringBuilder();
        response.AppendLine($"🔔 <b>Следующая пара:</b>");
        response.AppendLine($"📖 {nextLesson.Subject}");
        response.AppendLine($"⏰ Время: {nextLesson.Time}");
        response.AppendLine($"⏳ Начнется через: <b>{timeToStart.Hours}ч. {timeToStart.Minutes}мин.</b>");

        await botClient.SendTextMessageAsync(chatId, response.ToString(), parseMode: ParseMode.Html, cancellationToken: ct);
    }
}