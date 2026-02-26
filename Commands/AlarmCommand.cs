using System.Text;
using System.Globalization;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ScheduleBot.Commands;

public class AlarmCommand : ICommand
{
    private readonly IScheduleRepository _repository;
    public string CommandName => "/alarm";

    public AlarmCommand(IScheduleRepository repository) => _repository = repository;

    public async Task ExecuteAsync(Update update, ITelegramBotClient botClient, CancellationToken ct)
    {
        var chatId = update.Message!.Chat.Id;
        var text = update.Message.Text ?? "";
        var parts = text.Split(' ');

        if (parts.Length < 2)
        {
            await botClient.SendTextMessageAsync(chatId, "🔔 Укажи группу. Пример: <code>/alarm 9А</code>", parseMode: ParseMode.Html);
            return;
        }

        var schedule = _repository.Load();
        var group = schedule.GetGroup(parts[1]);
        var now = DateTime.Now.TimeOfDay;

        var currentDay = DateTime.Now.ToString("dddd", CultureInfo.InvariantCulture);
        var daySchedule = group?.GetDay(currentDay);

        if (daySchedule == null || !daySchedule.HasLessons)
        {
            await botClient.SendTextMessageAsync(chatId, "Сегодня пар нет, отдыхай!");
            return;
        }

        // Ищем пару, которая идет ПРЯМО СЕЙЧАС
        var currentLesson = daySchedule.Lessons.FirstOrDefault(l =>
            daySchedule.GetStartTime(l.Time) <= now && daySchedule.GetEndTime(l.Time) >= now);

        if (currentLesson == null)
        {
            await botClient.SendTextMessageAsync(chatId, "Сейчас у тебя перемена или пары уже закончились.");
            return;
        }

        var timeLeft = daySchedule.GetEndTime(currentLesson.Time) - now;

        await botClient.SendTextMessageAsync(
            chatId: chatId,
            text: $"⏳ Текущая пара: <b>{currentLesson.Subject}</b>\n" +
                  $"🔔 До звонка осталось: <b>{timeLeft.Minutes} мин. {timeLeft.Seconds} сек.</b>\n\n" +
                  $"<i>Держись, немного осталось!</i>",
            parseMode: ParseMode.Html
        );
    }
}