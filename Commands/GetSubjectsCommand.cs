using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
namespace ScheduleBot.Commands;

public class GetSubjectsCommand : ICommand
{
    private readonly IScheduleRepository _repository;
    public string CommandName => "/subjects";

    public GetSubjectsCommand(IScheduleRepository repository) => _repository = repository;

    public async Task ExecuteAsync(Update update, ITelegramBotClient botClient, CancellationToken ct)
    {
        var chatId = update.Message!.Chat.Id;
        var text = update.Message.Text ?? "";
        var parts = text.Split(' ');

        if (parts.Length < 2)
        {
            await botClient.SendTextMessageAsync(chatId, "📚 Укажите группу. Пример: <code>/subjects 9А</code>", parseMode: ParseMode.Html);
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

        // Получаем все уникальные названия предметов для этой группы
        var uniqueSubjects = group.Days
            .SelectMany(d => d.Lessons)
            .Select(l => l.Subject)
            .Distinct()
            .OrderBy(s => s)
            .ToList();

        if (!uniqueSubjects.Any())
        {
            await botClient.SendTextMessageAsync(chatId, "В расписании этой группы пока нет предметов.");
            return;
        }

        var sb = new StringBuilder();
        sb.AppendLine($"📚 <b>Список предметов группы {group.Group}:</b>");
        sb.AppendLine("-------------------------------");

        foreach (var subject in uniqueSubjects)
        {
            sb.AppendLine($"🔹 {subject}");
        }

        sb.AppendLine("-------------------------------");
        sb.AppendLine($"<i>Всего предметов: {uniqueSubjects.Count}</i>");

        await botClient.SendTextMessageAsync(
            chatId: chatId,
            text: sb.ToString(),
            parseMode: ParseMode.Html,
            cancellationToken: ct
        );
    }
}