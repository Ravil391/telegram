using ScheduleBot.Commands;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;

class Program
{
    public static async Task Main()
    {
        Console.WriteLine("Запуск бота...");

        // ВАЖНО: В реальных проектах токен лучше хранить в переменных окружения
        var token = "7824515301:AAFA_Oc3iTETa0CWvIVlSz0NL26yFX8RM4k";
        var botClient = new TelegramBotClient(token);

        // 1. Инициализируем репозиторий (указываем путь к файлу)
        // Он автоматически создаст "рыбу" JSON, если файла нет.
        var repository = new JsonScheduleRepository("schedule.json");

        // 2. Создаём диспетчер и регистрируем ВСЕ команды
        var dispatcher = new CommandDispatcher();

        // Простые команды
        dispatcher.Register("/start", new StartCommand());
        dispatcher.Register("/help", new HelpCommand());

        // Команды с репозиторием (теперь они будут работать)
        dispatcher.Register("/today", new TodayCommand(repository));
        dispatcher.Register("/week", new WeekCommand(repository));
        dispatcher.Register("/next", new NextLessonCommand(repository));
        dispatcher.Register("/alarm", new AlarmCommand(repository));
        dispatcher.Register("/subjects", new GetSubjectsCommand(repository));
        dispatcher.Register("/free", new FreeDaysCommand(repository));
        dispatcher.Register("/top", new TopGroupsCommand(repository));

        using var cts = new CancellationTokenSource();
        var receiverOptions = new ReceiverOptions { AllowedUpdates = Array.Empty<UpdateType>() };

        // 3. Запуск прослушивания
        botClient.StartReceiving(
            updateHandler: async (client, update, ct) => await dispatcher.DispatchAsync(update, client, ct),
            pollingErrorHandler: HandleErrorAsync,
            receiverOptions: receiverOptions,
            cancellationToken: cts.Token);

        var me = await botClient.GetMeAsync();
        Console.WriteLine($"Бот запущен и готов к работе: @{me.Username}");
        Console.WriteLine("Нажмите Enter для выхода...");
        Console.ReadLine();

        cts.Cancel();
    }

    static Task HandleErrorAsync(ITelegramBotClient bot, Exception ex, CancellationToken ct)
    {
        // Базовая обработка ошибок в консоли
        var errorMessage = ex switch
        {
            Telegram.Bot.Exceptions.ApiRequestException apiEx => $"Telegram API Error:\n[{apiEx.ErrorCode}]\n{apiEx.Message}",
            _ => ex.ToString()
        };

        Console.WriteLine(errorMessage);
        return Task.CompletedTask;
    }
}