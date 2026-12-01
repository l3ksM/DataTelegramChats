using DataTelegramChats.Interfaces;
using Microsoft.Data.SqlClient;
using System.Text;
using System.Text.Json;
using TL;
using DataTelegramChats.Helpers;

namespace DataTelegramChats.Classes
{
    public class ExportMessage : IMessageExport
    {
        private readonly ITelegramClient _telegram; // Тот же самый клиент
        private string ConnectionString = Properties.Resources.ConnectionStringToDB;
        public ExportMessage(ITelegramClient telegram)
        {
            _telegram = telegram;
        }
        public async Task SaveMessagesAsync(InputPeer peer, int messageCount, string format)
        {
            var client = _telegram.GetClient();
            // 1. Формируем путь и имя файла
            string folderPath = PathExport();
            string baseFileName = peer switch
            {
                InputPeerUser u => $"user_{u.user_id}",
                InputPeerChat c => $"chat_{c.chat_id}",
                InputPeerChannel ch => $"channel_{ch.channel_id}",
                _ => $"peer_{peer.ID}"
            };
            string fullPath = Path.Combine(folderPath, $"{baseFileName}.txt");

            List<TL.Message> allMessages = new List<TL.Message>();

            int totalReceived = 0;
            int limit = 100; // Размер порции за один запрос
            int offsetId = 0; // Начальное смещение
            Dictionary<long, TL.User> users = new Dictionary<long, TL.User>();

            while (totalReceived < messageCount)
            {
                // Получаем историю сообщений для конкретного чата
                var historyBase = await client.Messages_GetHistory(peer, limit: limit, offset_id: offsetId);

                // Унифицированный разбор ответа
                var (currentMessages, foundUsers) = TelegramHelpers.ExtractMessagesAndUsersFromHistory(historyBase);
                TelegramHelpers.MergeUsers(users, foundUsers);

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

            // Подготовка данных для сохранения
            var dataToSave = allMessages.Select(msg => new {
                Date = msg.date,
                Sender = GetSenderName(msg, users),
                Text = msg.message
            }).ToList();

            if (format == "JSON")
            {
                await SaveToJson(dataToSave, peer);
            }
            else if (format == "SQL")
            {
                await SaveToSql(dataToSave, peer);
            }
            else // Текст по умолчанию
            {
                // 2. Записываем в файл
                using (StreamWriter sw = new StreamWriter(fullPath, append: false, Encoding.UTF8))
                {
                    foreach (var msg in allMessages)
                    {
                        string senderName = "System/Unknown";

                        // Определяем отправителя
                        if (msg.from_id != null && users.TryGetValue(msg.from_id.ID, out var user))
                        {
                            senderName = $"{user.first_name} {user.last_name}".Trim();
                        }
                        else if (msg.from_id == null)
                        {
                            senderName = "Channel/Admin";
                        }

                        sw.WriteLine($"{msg.date:yyyy-MM-dd HH:mm:ss} | {senderName}: {msg.message}");
                    }
                }
            }
        }

        private async Task SaveToJson(object data, InputPeer peer)
        {
            string path = Path.Combine(PathExport(), $"{GetFileName(peer)}.json");
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(path, json);
        }

        private async Task SaveToSql(IEnumerable<dynamic> data, InputPeer peer)
        {
            using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            foreach (var item in data)
            {
                using var cmd = new SqlCommand(
                    "INSERT INTO Messages (PeerId, Date, Sender, Content) VALUES (@p, @d, @s, @c)", conn);
                cmd.Parameters.AddWithValue("@p", peer.ID);
                cmd.Parameters.AddWithValue("@d", item.Date);
                cmd.Parameters.AddWithValue("@s", item.Sender ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@c", item.Text ?? "");
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private string GetSenderName(TL.Message msg, Dictionary<long, TL.User> users)
        {
            if (msg.from_id != null && users.TryGetValue(msg.from_id.ID, out var user))
                return $"{user.first_name} {user.last_name}".Trim();
            return "System/Channel";
        }

        private string PathExport()
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string exportFolder = Path.Combine(desktopPath, "Telegram_Exports", DateTime.Now.ToString("dd.MM"));

            if (!Directory.Exists(exportFolder))
                Directory.CreateDirectory(exportFolder);

            return exportFolder;
        }

        private string GetFileName(InputPeer peer) => peer is InputPeerUser u ? $"user_{u.user_id}" : $"chat_{peer.ID}";
    }
}
