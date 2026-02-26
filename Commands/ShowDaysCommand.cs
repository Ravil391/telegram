using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace ScheduleBot.Commands;

public class ShowDaysCommand : ICommand
{
    public string CommandName => "show_days"; // Префикс из кнопки

    public async Task ExecuteAsync(Update update, ITelegramBotClient botClient, CancellationToken ct)
    {
        var callback = update.CallbackQuery;
        var groupName = callback!.Data!.Split(':')[1]; // Получаем "9A" из "show_days:9A"

        var keyboard = new InlineKeyboardMarkup(new[]
        {
            new [] { InlineKeyboardButton.WithCallbackData("Сегодня", $"get_sched:{groupName}:today") },
            new [] { InlineKeyboardButton.WithCallbackData("Завтра", $"get_sched:{groupName}:tomorrow") },
            new [] { InlineKeyboardButton.WithCallbackData("⬅️ Назад к группам", "/menu") }
        });

        await botClient.EditMessageTextAsync(
            callback.Message!.Chat.Id,
            callback.Message.MessageId,
            $"📍 Группа: <b>{groupName}</b>\nЧто именно показать?",
            parseMode: Telegram.Bot.Types.Enums.ParseMode.Html,
            replyMarkup: keyboard,
            cancellationToken: ct);
    }
}