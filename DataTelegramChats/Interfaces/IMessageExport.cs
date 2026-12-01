using TL;

namespace DataTelegramChats.Interfaces
{
    public interface IMessageExport
    {
        Task SaveMessagesAsync(InputPeer peer, int count, string format);
    }
}
