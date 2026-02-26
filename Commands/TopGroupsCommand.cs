using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ScheduleBot.Commands;

public class TopGroupsCommand : ICommand
{
    private readonly IScheduleRepository _repository;
    public string CommandName => "/top";

    public TopGroupsCommand(IScheduleRepository repository) => _repository = repository;

    public async Task ExecuteAsync(Update update, ITelegramBotClient botClient, CancellationToken ct)
    {
        var chatId = update.Message!.Chat.Id;
        var schedule = _repository.Load();

        if (schedule.Groups.Count == 0)
        {
            await botClient.SendTextMessageAsync(chatId, "📭 База групп пуста.");
            return;
        }

        // Вычисляем общую нагрузку для каждой группы (суммарное кол-во пар за все дни)
        var leaderboard = schedule.Groups
            .Select(g => new
            {
                Name = g.Group,
                TotalLessons = g.Days.Sum(d => d.Lessons.Count)
            })
            .OrderByDescending(x => x.TotalLessons)
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine("🏆 <b>Рейтинг учебной нагрузки</b>");
        sb.AppendLine("<i>(суммарное кол-во пар в неделю)</i>");
        sb.AppendLine("-------------------------------");

        for (int i = 0; i < leaderboard.Count; i++)
        {
            string medal = i switch
            {
                0 => "🥇",
                1 => "🥈",
                2 => "🥉",
                _ => "📖"
            };

            sb.AppendLine($"{medal} <b>{leaderboard[i].Name}</b> — {leaderboard[i].TotalLessons} пар");
        }

        sb.AppendLine("-------------------------------");
        sb.AppendLine($"📊 <i>Средняя нагрузка: {Math.Round(leaderboard.Average(x => x.TotalLessons), 1)} пар</i>");

        await botClient.SendTextMessageAsync(
            chatId: chatId,
            text: sb.ToString(),
            parseMode: ParseMode.Html,
            cancellationToken: ct
        );
    }
}