using DataTelegramChats.Interfaces;
using TL;
using DataTelegramChats.Helpers;

namespace DataTelegramChats.Classes
{
    public class MessageLoader : IMessageLoader
    {
        private readonly ITelegramClient _telegram; // Тот же самый клиент

        public MessageLoader(ITelegramClient telegram)
        {
            _telegram = telegram;
        }

        public async Task<List<string>> GetRecentMessagesAsync(InputPeer peer)
        {
            var client = _telegram.GetClient();
            var cutoffTime = DateTime.UtcNow.AddHours(-24);
            var allMessages = new List<string>();
            int offsetId = 0;
            bool haveMessages = false; // Флаг наличия сообщений за последние 24 часов
            Dictionary<long, TL.User> users = new Dictionary<long, TL.User>();

            while (true)
            {
                // Запрашиваем сообщения с учётом смещения
                var historyBase = await client.Messages_GetHistory(peer, limit: 100, offset_id: offsetId);

                // Унифицированный разбор ответа
                var (currentMessages, foundUsers) = TelegramHelpers.ExtractMessagesAndUsersFromHistory(historyBase);
                TelegramHelpers.MergeUsers(users, foundUsers);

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

                    string senderName;
                    if (msg.from_id != null && users.TryGetValue(msg.from_id.ID, out var user))
                    {
                        senderName = $"{user.first_name} {user.last_name}".Trim();
                        allMessages.Add($"Текст сообщения: {msg.message}\nОтправитель: {senderName}");
                    }
                    else if (msg.from_id == null)
                    {
                        senderName = "Channel/Admin";
                        allMessages.Add($"Текст сообщения: {msg.message}\nОтправитель: {senderName}");
                    }
                }

                // Если нашли старое сообщение, прерываем цикл — все нужные сообщения собраны
                if (foundOlderMessage)
                    break;

                // Обновляем offsetId: берём ID последнего (самого старого в текущей порции) и уменьшаем,
                // чтобы получить следующий набор более старых сообщений
                var last = currentMessages.LastOrDefault();
                if (last != null)
                {
                    var nextOffset = last.id - 1;
                    if (nextOffset <= 0) break; // безопасная защита от неверных id
                    offsetId = nextOffset;
                }
                else
                {
                    break;
                }
            }

            // Если не нашли ни одного сообщения за последние 24 часа — возвращаем пустой список
            if (!haveMessages)
                return new List<string>();

            return allMessages;
        }
    }
}
