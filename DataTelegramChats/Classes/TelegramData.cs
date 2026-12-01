using DataTelegramChats.Interfaces;
using System.Data;
using TL;

namespace DataTelegramChats.Classes
{
    public class TelegramData : ITelegramData
    {
        private readonly ITelegramClient _telegramClient;

        public TelegramData(ITelegramClient telegramClient)
        {
            _telegramClient = telegramClient;
        }

        /// <summary>
        /// Загружает все чаты и пользователей из Telegram
        /// </summary>
        async Task<DataDialogs> ITelegramData.LoadDialogsAsync()
        {
            var dialogs = await _telegramClient.GetAllDialogsAsync();

            return new DataDialogs
            {
                Chats = dialogs.chats.Values.ToList(),
                Users = dialogs.users.Values.Cast<UserBase>().ToList()
            };
        }
    }
}
