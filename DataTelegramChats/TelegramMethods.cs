using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TL;
using WTelegram;

namespace DataTelegramChats
{
    public class TelegramMethods
    {
        static int apiId = 39912430;
        static string apiHash = "e48a17f7647bb729bcc8972f33a2efc7";
        static string number = "";
        static private WTelegram.Client _client;
        static private TaskCompletionSource<string> _codeReady;
        static private TaskCompletionSource<string> _passwordReady;
        public static async void EntryCode(string nubmerTextBox)
        {
            number = nubmerTextBox;
            // Инициализация клиента с методом-конфигуратором
            _client = new WTelegram.Client(Config);

            // Запуск процесса входа. Метод сам запросит нужные данные через Config.
            var user = await _client.LoginUserIfNeeded();
            MessageBox.Show($"Вы вошли как {user.first_name}");
            MainForm window = new MainForm();
            window.ShowDialog();
        }

        public static async void SendCode(string codeTextBox)
        {
            // Передаем текст из поля ввода в ожидающий Task
            _codeReady?.SetResult(codeTextBox);
        }

        public static void SendPassword(string password)
        {
            _passwordReady?.SetResult(password);
        }

        private static string Config(string what)
        {
            switch (what)
            {
                case "api_id": return "39912430";
                case "api_hash": return "e48a17f7647bb729bcc8972f33a2efc7";
                case "phone_number": return number; // Данные из TextBox
                case "verification_code":
                    // 1. Инициализируем "ожидалку"
                    _codeReady = new TaskCompletionSource<string>();



                    // 3. Ждем, пока в _codeReady запишут результат (код из TextBox)
                    return _codeReady.Task.Result;
                case "password":
                    _passwordReady = new TaskCompletionSource<string>();
                    _2FAForm form = new _2FAForm();
                    form.ShowDialog();
                    return _passwordReady.Task.Result;
                // Если включена 2FA
                default: return null;
            }
        }


        public static async Task<List<ChatBase>> GetTitleDialogs()
        {
            // Получаем все диалоги пользователя
            var dialogs = await _client.Messages_GetAllDialogs();
            // Возвращаем список чатов (группы, каналы, пользователи)
            return dialogs.chats.Values.ToList();
        }

        public static async Task<List<UserBase>> GetTitleUsers()
        {
            // Получаем все диалоги пользователя
            var dialogs = await _client.Messages_GetAllDialogs();
            // Возвращаем список чатов (группы, каналы, пользователи)
            // Приводим все элементы к базовому типу UserBase
            return dialogs.users.Values.Cast<UserBase>().ToList();
        }

        public static async void ExportSelectedDialogs(ChatBase chat, int messageCount)
        {
            // Получаем путь к рабочему столу текущего пользователя
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            // Создаем там подпапку, чтобы не засорять экран файлами
            string exportFolder = Path.Combine(desktopPath, "Telegram_Exports");

            if (!Directory.Exists(exportFolder))
                Directory.CreateDirectory(exportFolder);

            exportFolder = Path.Combine(exportFolder, $"{DateTime.Now.Day}.{DateTime.Now.Month}");
            if (!Directory.Exists(exportFolder))
                Directory.CreateDirectory(exportFolder);

            string fileName = Path.Combine(exportFolder, $"{chat.Title}_{chat.ID}.txt");

            // Создаем словарь для быстрого поиска имен
            // Библиотека WTelegramClient в базовом классе имеет свойство UsersDict (в новых версиях) 
            // или мы можем обратиться к нему через приведение типов:
            List<TL.Message> allMessages = new List<TL.Message>();
            int totalReceived = 0;
            int limit = 100; // Размер порции за один запрос
            int offsetId = 0; // Начальное смещение
            //var historyBase = await _client.Messages_GetHistory(chat, limit: limit, offset_id: offsetId);
            Dictionary<long, TL.User> users = new Dictionary<long, TL.User>();


            while (totalReceived <= messageCount)
            {
                // Получаем историю сообщений для конкретного чата
                var historyBase = await _client.Messages_GetHistory(chat, limit: limit, offset_id: offsetId);

                // Извлекаем сообщения и пользователей из ответа
                List<TL.Message> currentMessages = new List<TL.Message>();
                if (historyBase is Messages_Messages mm)
                {
                    currentMessages = mm.messages.OfType<TL.Message>().ToList();
                    MergeUsers(users, mm.users);
                }
                else if (historyBase is Messages_ChannelMessages mcm)
                {
                    currentMessages = mcm.messages.OfType<TL.Message>().ToList();
                    MergeUsers(users, mcm.users);
                }
                else if (historyBase is Messages_MessagesSlice mms)
                {
                    currentMessages = mms.messages.OfType<TL.Message>().ToList();
                    MergeUsers(users, mms.users);
                }

                // Если сообщений нет, выходим из цикла
                if (!currentMessages.Any())
                    break;

                // Добавляем полученные сообщения в общий список
                allMessages.AddRange(currentMessages);
                totalReceived += currentMessages.Count;

                // Обновляем offsetId для следующего запроса (ID последнего сообщения в текущей порции)
                offsetId = currentMessages.Last().id;

                // Если получили больше, чем нужно, обрезаем список
                if (totalReceived > messageCount)
                {
                    int excess = totalReceived - messageCount;
                    allMessages.RemoveRange(allMessages.Count - excess, excess);
                    totalReceived = messageCount;
                }
            }

            // Записываем все собранные сообщения в файл
            using (StreamWriter sw = new StreamWriter(fileName, append: false, encoding: Encoding.UTF8))
            {
                foreach (var msg in allMessages)
                {
                    string senderName = "Неизвестно";

                    if (msg.from_id != null)
                    {
                        if (users.TryGetValue(msg.from_id.ID, out var user))
                        {
                            senderName = $"{user.first_name} {user.last_name}".Trim();
                        }
                    }
                    else if (msg.peer_id is PeerChannel)
                    {
                        senderName = chat.Title;
                    }

                    sw.WriteLine($"{msg.message} | {senderName} | [{msg.date}] | Чат: {chat.ID}");
                }
            }

            MessageBox.Show($"История чата '{chat.Title}' ({totalReceived} сообщений) сохранена в {fileName}");
        }

        // Вспомогательный метод для объединения словарей пользователей
        private static void MergeUsers(Dictionary<long, TL.User> target, Dictionary<long, TL.User> source)
        {
            foreach (var user in source)
            {
                if (!target.ContainsKey(user.Key))
                    target[user.Key] = user.Value;
            }
        }

        public static async void ExportSelectedUsers(UserBase user, int messageCount)
        {
            // Получаем путь к рабочему столу текущего пользователя
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            // Создаем там подпапку, чтобы не засорять экран файлами
            string exportFolder = Path.Combine(desktopPath, "Telegram_Exports");

            if (!Directory.Exists(exportFolder))
                Directory.CreateDirectory(exportFolder);

            exportFolder = Path.Combine(exportFolder, $"{DateTime.Now.Day}.{DateTime.Now.Month}");
            if (!Directory.Exists(exportFolder))
                Directory.CreateDirectory(exportFolder);

            string fileName = Path.Combine(exportFolder, $"{user.MainUsername}_{user.ID}.txt");

            // Создаем словарь для быстрого поиска имен
            // Библиотека WTelegramClient в базовом классе имеет свойство UsersDict (в новых версиях) 
            // или мы можем обратиться к нему через приведение типов:
            List<TL.Message> allMessages = new List<TL.Message>();
            int totalReceived = 0;
            int limit = 100; // Размер порции за один запрос
            int offsetId = 0; // Начальное смещение
            Dictionary<long, TL.User> users = new Dictionary<long, TL.User>();


            while (totalReceived <= messageCount)
            {
                // Получаем историю сообщений для конкретного чата
                var historyBase = await _client.Messages_GetHistory(user, limit: limit, offset_id: offsetId);

                // Извлекаем сообщения и пользователей из ответа
                List<TL.Message> currentMessages = new List<TL.Message>();
                if (historyBase is Messages_Messages mm)
                {
                    currentMessages = mm.messages.OfType<TL.Message>().ToList();
                    MergeUsers(users, mm.users);
                }
                else if (historyBase is Messages_ChannelMessages mcm)
                {
                    currentMessages = mcm.messages.OfType<TL.Message>().ToList();
                    MergeUsers(users, mcm.users);
                }
                else if (historyBase is Messages_MessagesSlice mms)
                {
                    currentMessages = mms.messages.OfType<TL.Message>().ToList();
                    MergeUsers(users, mms.users);
                }

                // Если сообщений нет, выходим из цикла
                if (!currentMessages.Any())
                    break;

                // Добавляем полученные сообщения в общий список
                allMessages.AddRange(currentMessages);
                totalReceived += currentMessages.Count;

                // Обновляем offsetId для следующего запроса (ID последнего сообщения в текущей порции)
                offsetId = currentMessages.Last().id;

                // Если получили больше, чем нужно, обрезаем список
                if (totalReceived > messageCount)
                {
                    int excess = totalReceived - messageCount;
                    allMessages.RemoveRange(allMessages.Count - excess, excess);
                    totalReceived = messageCount;
                }
            }

            // Записываем все собранные сообщения в файл
            using (StreamWriter sw = new StreamWriter(fileName, append: false, encoding: Encoding.UTF8))
            {
                foreach (var msg in allMessages)
                {
                    string senderName = "Неизвестно";

                    if (msg.from_id != null)
                    {
                        if (users.TryGetValue(msg.from_id.ID, out var user_writer))
                        {
                            senderName = $"{user_writer.first_name} {user_writer.last_name}".Trim();
                        }
                    }
                    else if (msg.peer_id is PeerChannel)
                    {
                        senderName = user.ID.ToString();
                    }

                    sw.WriteLine($"{msg.message} | {senderName} | [{msg.date}] | Чат: {user.ID}");
                }
            }

            MessageBox.Show($"История чата '{user.MainUsername}' ({totalReceived} сообщений) сохранена в {fileName}");
        }

        public static async Task<List<string>> GetRecentMessagesAsync(ChatBase chat)
        {
            var cutoffTime = DateTime.UtcNow.AddHours(-24);
            var allMessages = new List<string>();
            int offsetId = 0;
            bool haveMessages = false; // Флаг наличия сообщений за последние 24 час

            while (true)
            {
                // Запрашиваем сообщения с учётом смещения
                var historyBase = await _client.Messages_GetHistory(chat, limit: 100, offset_id: offsetId);

                // Извлекаем сообщения из ответа
                List<TL.Message> currentMessages = ExtractMessagesFromHistory(historyBase);

                // Если сообщений нет в ответе, выходим из цикла
                if (!currentMessages.Any())
                    break;

                bool foundOlderMessage = false;

                foreach (var msg in currentMessages)
                {
                    // Если сообщение старше 24 часов, прерываем обработку текущей порции
                    if (msg.date < cutoffTime)
                    {
                        foundOlderMessage = true;
                        break;
                    }

                    // Помечаем, что нашли хотя бы одно сообщение за последние 24 часа
                    haveMessages = true;

                    if (!string.IsNullOrEmpty(msg.message))
                    {
                        // Получаем имя отправителя (упрощённо)
                        string senderName = msg.from_id?.ToString() ?? "Неизвестно";
                        allMessages.Add($"Текст сообщения: {msg.message}\nОтправитель: {senderName}");
                    }
                }

                // Если нашли старое сообщение, прерываем цикл — все нужные сообщения собраны
                if (foundOlderMessage)
                    break;

                // Обновляем offsetId: берём ID последнего сообщения в текущей порции
                offsetId = currentMessages.Last().id;
                if (!haveMessages)
                {                    
                    return new List<string>(); // Возвращаем пустой список
                }

                return allMessages;

            }
            return allMessages;

            /* var cutoffTime = DateTime.UtcNow.AddHours(-24);
             var allMessages = new List<string>();
             int offsetId = 0;


             while (true)
             {
                 var historyBase = await _client.Messages_GetHistory(chat, limit: 100);

                 if (historyBase.Count == 0) break;

                 foreach (var abstractMsg in historyBase.Messages.Reverse())
                 {
                     if (abstractMsg is TL.Message msg && abstractMsg.Date >= cutoffTime)
                     {

                         if (!string.IsNullOrEmpty(msg.message))
                             allMessages.Add($"Текст сообщения: {msg.message}\n Отправитель: {msg.from_id}");
                     }
                     else if (abstractMsg.Date < cutoffTime)
                     {
                         return allMessages; // Все нужные сообщения получены
                     }
                 }

             }

             return allMessages;*/
        }

        public static async Task<List<string>> GetRecentMessagesFromUsersAsync(UserBase user)
        {
            var cutoffTime = DateTime.UtcNow.AddHours(-24);
            var allMessages = new List<string>();
            int offsetId = 0;
            bool haveMessages = false; // Флаг наличия сообщений за последние 24 час

            while (true)
            {
                // Запрашиваем сообщения с учётом смещения
                var historyBase = await _client.Messages_GetHistory(user, limit: 100, offset_id: offsetId);

                // Извлекаем сообщения из ответа
                List<TL.Message> currentMessages = ExtractMessagesFromHistory(historyBase);

                // Если сообщений нет в ответе, выходим из цикла
                if (!currentMessages.Any())
                    break;

                bool foundOlderMessage = false;

                foreach (var msg in currentMessages)
                {
                    // Если сообщение старше 24 часов, прерываем обработку текущей порции
                    if (msg.date < cutoffTime)
                    {
                        foundOlderMessage = true;
                        break;
                    }

                    // Помечаем, что нашли хотя бы одно сообщение за последние 24 часа
                    haveMessages = true;

                    if (!string.IsNullOrEmpty(msg.message))
                    {
                        // Получаем имя отправителя (упрощённо)
                        string senderName = msg.from_id?.ToString() ?? "Неизвестно";
                        allMessages.Add($"Текст сообщения: {msg.message}\nОтправитель: {senderName}");
                    }
                }

                // Если нашли старое сообщение, прерываем цикл — все нужные сообщения собраны
                if (foundOlderMessage)
                    break;

                // Обновляем offsetId: берём ID последнего сообщения в текущей порции
                offsetId = currentMessages.Last().id;
                if (!haveMessages)
                {
                    MessageBox.Show(
                        "За последние 24 часа в этом чате не найдено сообщений.",
                        "Информация",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return new List<string>(); // Возвращаем пустой список
                }

                return allMessages;

            }
            return allMessages;
        }

        public static async Task SendSummaryAsync(UserBase targetChat, string summary)
        {
            await _client.Messages_SendMessage(targetChat, summary, random_id: Helpers.RandomLong());
        }

        // Вспомогательный метод для извлечения сообщений из разных типов ответов API
        private static List<TL.Message> ExtractMessagesFromHistory(object historyBase)
        {
            if (historyBase is Messages_Messages mm)
                return mm.messages.OfType<TL.Message>().ToList();
            else if (historyBase is Messages_ChannelMessages mcm)
                return mcm.messages.OfType<TL.Message>().ToList();
            else if (historyBase is Messages_MessagesSlice mms)
                return mms.messages.OfType<TL.Message>().ToList();
            else
                return new List<TL.Message>();
        }

    }
}



