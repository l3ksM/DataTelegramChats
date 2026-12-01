using DataTelegramChats.Interfaces;
using TL;
using WTelegram;

namespace DataTelegramChats.Classes
{
    public class SendAnalyze : ISendAnalyze
    {
        private readonly ITelegramClient _telegram; // Тот же самый клиент
        public SendAnalyze(ITelegramClient telegram) 
        {
            _telegram = telegram;
        }

        public async Task SendSummaryAsync(UserBase targetChat, string summary)
        {
            var client = _telegram.GetClient();
            await client.Messages_SendMessage(targetChat, summary, random_id: Helpers.RandomLong());
        }
    }
}
