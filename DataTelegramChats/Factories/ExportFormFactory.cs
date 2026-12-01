using DataTelegramChats.Interfaces;
using TL;

namespace DataTelegramChats.Factories
{
    public class ExportFormFactory : IExportFormFactory
    {
        private readonly IMessageExport _messageExport;

        public ExportFormFactory(IMessageExport messageExport)
        {
            _messageExport = messageExport;
        }

        public ExportForm Create(IEnumerable<ChatBase> chats, IEnumerable<UserBase> users)
        {
            // Предпочтительнее: дать ExportForm конструктор, принимающий данные напрямую.
            return new ExportForm(_messageExport, chats.ToList(), users.ToList());
        }
    }
}
