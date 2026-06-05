using EnglishLearningBot.Models;
using EnglishLearningBot.Services.ES_1;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

string token = "8614888914:AAFv-UZBPljHDROB2i6NLgaNVe1xbsPv_Gk";

var bot = new TelegramBotClient(token);

var esOneService = new ESOneService(bot);

using CancellationTokenSource cts = new();

ReceiverOptions receiverOptions = new()
{
    AllowedUpdates = []
};

Dictionary<long, ESStatuse> userStatuses = new();

bot.StartReceiving(
    updateHandler: HandleUpdateAsync,
    errorHandler: HandleErrorAsync,
    receiverOptions: receiverOptions,
    cancellationToken: cts.Token);

var me = await bot.GetMe();

Console.WriteLine($"Bot ishga tushdi: @{me.Username}");

Console.ReadLine();

cts.Cancel();



// ================= UPDATE HANDLER =================

async Task HandleUpdateAsync(
    ITelegramBotClient botClient,
    Update update,
    CancellationToken cancellationToken)
{
    if (update.Message is not { } message)
        return;

    if (message.Text is null)
        return;

    long chatId = message.Chat.Id;

    // Agar foydalanuvchi birinchi marta kirayotgan bo'lsa
    if (!userStatuses.ContainsKey(chatId))
    {
        userStatuses[chatId] = ESStatuse.ESNOT;
    }

    if (message.Text == "/start" || message.Text == "🔝 Asosiy Menyu")
    {

        await esOneService.SendMainMenuAsync(chatId);
    }
    else if(message.Text == "📕 4000 Essential English Words 1")
    {
        userStatuses[chatId] = ESStatuse.ESONE;

        await esOneService.SendLessonImageAsync(chatId);
        await esOneService.ESOneMurkup(chatId);
    }

    switch (message.Text)
    {
        case "📘 4000 Essential English Words 2":

            userStatuses[chatId] = ESStatuse.ESTWO;

            await botClient.SendMessage(
                chatId,
                "Hozircha tayyor emas");

            break;

        case "📙 4000 Essential English Words 3":

            userStatuses[chatId] = ESStatuse.ESTHREE;

            await botClient.SendMessage(
                chatId,
                "Hozircha tayyor emas");

            break;

        case "📗 4000 Essential English Words 4":

            userStatuses[chatId] = ESStatuse.ESFOUR;

            await botClient.SendMessage(
                chatId,
                "Hozircha tayyor emas");

            break;

        case "🎧 AUDIO and TRANSLATION 1️⃣":

            await botClient.SendMessage(
                chatId,
                "Hozircha tayyor emas");

            break;

        default:

            await botClient.SendMessage(
                chatId,
                "Iltimos menyudan tanlang.");

            break;
    }


    if (userStatuses[chatId] == ESStatuse.ESONE)
    {
        switch (message.Text)
        {
            case "📗 Unit 1️⃣":
                await esOneService.SendMessageUnit1(chatId);
                break;

            case "📗 Unit 2️⃣":
               // await esOneService.SendMessageUnit2(chatId);
                break;

            case "🎧 AUDIO and TRANSLATION 1️⃣":

                await esOneService.SendUnit1WordListAudio(chatId);
                break;

            case "📗 Word list 1️⃣":

                await esOneService.SendUnit1WordList(chatId);
                break;
            default:
                await botClient.SendMessage(
                    chatId,
                    "Iltimos menyudan tanlang.");
                break;

        }
    }
}

// ================= ERROR HANDLER =================

Task HandleErrorAsync(
    ITelegramBotClient botClient,
    Exception exception,
    CancellationToken cancellationToken)
{
    Console.WriteLine(exception.ToString());

    return Task.CompletedTask;
}