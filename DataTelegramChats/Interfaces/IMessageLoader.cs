using TL;

namespace DataTelegramChats.Interfaces
{
    public interface IMessageLoader
    {
        Task<List<string>> GetRecentMessagesAsync(InputPeer peer);
    }
}
