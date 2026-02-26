using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ScheduleBot.Commands;

public class FreeDaysCommand : ICommand
{
    private readonly IScheduleRepository _repository;
    public string CommandName => "/free";

    public FreeDaysCommand(IScheduleRepository repository) => _repository = repository;

    public async Task ExecuteAsync(Update update, ITelegramBotClient botClient, CancellationToken ct)
    {
        var chatId = update.Message!.Chat.Id;
        var text = update.Message.Text ?? "";
        var parts = text.Split(' ');

        if (parts.Length < 2)
        {
            await botClient.SendTextMessageAsync(chatId, "⛱ Укажите группу. Пример: <code>/free 9А</code>", parseMode: ParseMode.Html);
            return;
        }

        var groupName = parts[1];
        var schedule = _repository.Load();
        var group = schedule.GetGroup(groupName);

        if (group == null)
        {
            await botClient.SendTextMessageAsync(chatId, $"❌ Группа {groupName} не найдена.");
            return;
        }

        // Сортируем дни по возрастанию количества уроков
        var sortedDays = group.Days
            .OrderBy(d => d.Lessons.Count)
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine($"⛱ <b>Рейтинг легких дней для {group.Group}:</b>");
        sb.AppendLine("<i>(от меньшего количества пар к большему)</i>");
        sb.AppendLine("-------------------------------");

        foreach (var day in sortedDays)
        {
            string emoji = day.Lessons.Count switch
            {
                0 => "🥳", // Выходной
                1 => "😎", // 1 пара
                2 => "🙂", // 2 пары
                _ => "📚"  // Много пар
            };

            sb.AppendLine($"{emoji} <b>{day.Day}</b>: {day.Lessons.Count} пар(ы)");
        }

        await botClient.SendTextMessageAsync(
            chatId: chatId,
            text: sb.ToString(),
            parseMode: ParseMode.Html,
            cancellationToken: ct
        );
    }
}