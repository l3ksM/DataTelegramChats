using TL;

namespace DataTelegramChats.Interfaces
{
    public interface ISendAnalyze
    {
        Task SendSummaryAsync(UserBase targetChat, string summary);
    }
}
