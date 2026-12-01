using TL;

namespace DataTelegramChats.Interfaces
{
    public interface IAnalysisFormFactory
    {
        AnalysisForm Create(IEnumerable<ChatBase> chats, IEnumerable<UserBase> users);
    }
}
