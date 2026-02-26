using Telegram.Bot;
using Telegram.Bot.Types;

namespace ScheduleBot.Commands;

public class HelpCommand : ICommand
{
    public async Task ExecuteAsync(Update update, ITelegramBotClient botClient, CancellationToken ct)
    {
        var chatId = update.Message!.Chat.Id;
        string text = "Доступные команды:\n" +
                      "/start - приветствие\n" +
                      "/help - помощь\n" +
                      "/today [группа] - расписание на сегодня\n" +
                      "/week [группа] - расписание на неделю \n" +
                      "/next [группа] — «Что дальше?»\n" +
                      "/alarm [группа] — «Сколько еще терпеть?»\n" +
                      "/subjects [группа] — «К чему готовиться?»\n" +
                      "/free [группа] — «Рейтинг халявы»\n" +
                      "/top — «Битва факультетов»\n";


        await botClient.SendTextMessageAsync(chatId, text, cancellationToken: ct);
    }
}