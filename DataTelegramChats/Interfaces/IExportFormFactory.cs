using TL;

namespace DataTelegramChats.Interfaces
{
    public interface IExportFormFactory
    {
        ExportForm Create(IEnumerable<ChatBase> chats, IEnumerable<UserBase> users);
    }
}