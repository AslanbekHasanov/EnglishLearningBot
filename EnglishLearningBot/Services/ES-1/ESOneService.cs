using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace EnglishLearningBot.Services.ES_1;

public class ESOneService
{
    private readonly ITelegramBotClient _bot;

    public ESOneService(ITelegramBotClient bot)
    {
        _bot = bot;
    }

    public async Task SendUnit1WordList(long chatId)
    {
        var wordList = await ESOneUnit1WordList(chatId);
       
        var medias = new IAlbumInputMedia[]
        {
            new InputMediaPhoto(
                InputFile.FromStream(
                    File.OpenRead("../../../Assets/Images/ES-1/Unit1/lesson1.jpg"),
                    "Lesson1.jpg"))
            {
                Caption = "🔎 Rasmiy bot: @Essential_english_wordsbot"
            },

            new InputMediaPhoto(
                InputFile.FromStream(
                    File.OpenRead("../../../Assets/Images/ES-1/Unit1/lesson2.jpg"),
                    "Lesson2.jpg"))
            {
                Caption = "🔎 Rasmiy bot: @Essential_english_wordsbot"
            },
        };

        await _bot.SendMediaGroup(
            chatId: chatId,
            media: medias);


        await _bot.SendMessage(
            chatId: chatId,
            text: "🔎 Rasmiy bot: @Essential_english_wordsbot",
            replyMarkup: wordList);
    }


    public async Task SendUnit1WordListAudio(long chatId)
    {
        var wordList = await ESOneUnit1WordList(chatId);

        //string imagePath = Path.Combine(
        //    Directory.GetCurrentDirectory(),
        //    "..",
        //    "..",
        //    "..",
        //    "Assets",
        //    "Audio",
        //    "ES-1",
        //    "");
        //if (!File.Exists(imagePath))
        //{
        //    await _bot.SendMessage(
        //        chatId,
        //        "Rasm topilmadi!");
        //    return;
        //}
        var medias = new IAlbumInputMedia[]
        {
            new InputMediaAudio(
                InputFile.FromStream(
                    File.OpenRead("../../../Assets/Audio/ES-1/Unit1/Afraid.mp3"),
                    "1.mp3"))
            {
                Caption = "💠 Afraid [adj.] — qo'rqqan, cho'chigan\r\n" +
                "✔️ »When someone is afraid, they feel \r\n" +
                "fear. »Agar kimdir qo'rqsa, qo'rquv his qiladi.\r\n\r\n" +
                "— The woman was afraid of what she saw.\r\n" +
                "— Boyagi ayol ko'rgan narsasidan qo'rqib ketdi.\r\n\r\n" +
                "🔎 Rasmiy bot: @Essential_english_wordsbot"
            },

            new InputMediaAudio(
                InputFile.FromStream(
                    File.OpenRead("../../../Assets/Audio/ES-1/Unit1/Agree.mp3"),
                    "2.mp3"))
            {
                Caption = "💠 Agree [v.] — rozi bo'lmoq, fikriga qo'shilmoq\r\n" +
                "✔️ »To agree is to say “yes” or to think the same way. »Rozi bo'lmoq biror narsaga " +
                "\"Ha\" demoq yoki bir xil fikrda bo'lmoq.\r\n\r\n" +
                "— A: The food is very good in that restaurant. B: I agree  with you.\r\n" +
                "— A: Haligi restorandagi ovqat juda yaxshi ekan. B: Ha, fikringga qo'shilaman.\r\n\r\n" +
                "🔎 Rasmiy bot: @Essential_english_wordsbot"
            },

            new InputMediaAudio(
                InputFile.FromStream(
                    File.OpenRead("../../../Assets/Audio/ES-1/Unit1/Angry.mp3"),
                    "3.mp3"))
            {
                Caption = "💠 Angry [adj.] — jahli chiqqan, badjahl\r\n" +
                "✔️ »When  someone is angry, they may want to speak loudly or fight. »Agar birortasini jahli chiqsa, u baland gapirgisi yoki urushgisi keladi.\r\n\r\n" +
                "— She didn’t do her homework,  so her father is angry.\r\n" +
                "— U uy vazifasini qilmadi, shuning uchun dadasining jahli chiqqan.\r\n\r\n" +
                "🔎 Rasmiy bot: @Essential_english_wordsbot"
            }
        };

        await _bot.SendMediaGroup(
            chatId: chatId,
            media: medias);


        await _bot.SendMessage(
            chatId: chatId,
            text: "🔎 Rasmiy bot: @Essential_english_wordsbot",
            replyMarkup: wordList);
    }

    public async Task SendMessageUnit1(long chatId)
    {

        ReplyKeyboardMarkup keyboard = await ESOneUnit1(chatId);

        await _bot.SendMessage(
            chatId: chatId,
            text: @"#daily_vocabulary #book_1 #essential_english_words #unit_1

            💠 4000 Essential English Words 💠

            📗 Book 1 | Unit 1

            🔹️ afraid - qo'rqqan, cho'chigan
            🔸️ agree - fikriga qo'shilmoq
            🔹️ angry - jahli chiqqan
            🔸️ arrive - yetib kelmoq
            🔹️ attack - hujum qilmoq
            🔸️ bottom - tagi, pasti
            🔹️ clever - aqilli, ziyrak
            🔸️ cruel - shafqatsiz
            🔹️ finally - ahiyri, vanihoyat
            🔸️ hide - yashirinmoq
            🔹️ hunt - ov qilmoq
            🔸️ lot - juda ko'p
            🔹️ middle - o'rta, markaz
            🔸️ moment - sekund, on
            🔹️ pleased - hursand, mamnun
            🔸️ promise - va'da bermoq
            🔹️ reply - javob bermoq
            🔸️ safe - hafsiz, behatar
            🔹️ trick - hiyla, nayrang
            🔸️ well - yaxshi

            🔎 Rasmiy bot: @Essential_english_wordsbot‌‌‌‌‌‌

            📖 Rasmiy kanal: @IQROedu_englishgrammar",
            replyMarkup: keyboard
            );
            

    }

    public async Task SendLessonImageAsync(long chatId)
    {
        string imagePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "..",
            "..",
            "..",
            "Assets",
            "Images",
            "ES-1",
            "lesson1.jpg");

        if (!File.Exists(imagePath))
        {
            await _bot.SendMessage(
                chatId,
                "Rasm topilmadi!");
            return;
        }

        await using FileStream stream =
            File.OpenRead(imagePath);

        await _bot.SendPhoto(
            chatId,
            photo: InputFile.FromStream(stream),
            caption: "📖 Essential English Words 1",
            replyMarkup: new ReplyKeyboardRemove());
    }

    public async Task SendMainMenuAsync(long chatId)
    {
        ReplyKeyboardMarkup keyboard = new(
        [
            [new KeyboardButton("📕 4000 Essential English Words 1")],
            [new KeyboardButton("📘 4000 Essential English Words 2")],
            [new KeyboardButton("📙 4000 Essential English Words 3")],
            [new KeyboardButton("📗 4000 Essential English Words 4")],
            [new KeyboardButton("📗 4000 Essential English Words 5")],
        ])
        {
            ResizeKeyboard = true
        };

        await _bot.SendMessage(
            chatId,
            "Kerakli kitobni tanlang:",
            replyMarkup: keyboard);
    }
    public async Task ESOneMurkup(long chatId)
    {
        ReplyKeyboardMarkup keyboard = new(
        [
            [new KeyboardButton("📗 BOOK PDF and AUDIO 📒"), new KeyboardButton("📗 APPENDIX 📒")],
            [new KeyboardButton("📗 Unit 1️⃣"), new KeyboardButton("📗 Unit 2️⃣"), new KeyboardButton("📗 Unit 3️⃣")],
            [new KeyboardButton("📗 Unit 1️⃣"), new KeyboardButton("📗 Unit 2️⃣"), new KeyboardButton("📗 Unit 3️⃣")],
            [new KeyboardButton("📗 Unit 1️⃣"), new KeyboardButton("📗 Unit 2️⃣"), new KeyboardButton("📗 Unit 3️⃣")],
        ])
        {
            ResizeKeyboard = true
        };

        await _bot.SendMessage(
            chatId,
            "Dasrlani tanlang",
            replyMarkup: keyboard);
    }

    private async Task<ReplyKeyboardMarkup> ESOneUnit1(long chatId)
    {
        ReplyKeyboardMarkup keyboard = new(
        [
            [new KeyboardButton("📗 Word list 1️⃣"), new KeyboardButton("📗 Reading 1️⃣")],
            [new KeyboardButton("📗 Exercise 1️⃣")],
            [new KeyboardButton("🔙 Orqaga"), new KeyboardButton("🔝 Asosiy Menyu")]
        ])
        {
            ResizeKeyboard = true
        };

        return keyboard;

    }

    private async Task<ReplyKeyboardMarkup> ESOneUnit1WordList(long chatId)
    {
        ReplyKeyboardMarkup keyboard = new(
        [
            [new KeyboardButton("🎧 AUDIO and TRANSLATION 1️⃣")],
            [new KeyboardButton("🔙 Orqaga"), new KeyboardButton("🔝 Asosiy Menyu")]
        ])
        {
            ResizeKeyboard = true
        };

        return keyboard;

    }
}