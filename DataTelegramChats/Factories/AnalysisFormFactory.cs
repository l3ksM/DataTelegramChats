using DataTelegramChats.Interfaces;
using TL;

namespace DataTelegramChats.Factories
{
    public class AnalysisFormFactory : IAnalysisFormFactory
    {
        private readonly IMessageLoader _messageLoader;
        private readonly ISendAnalyze _analyze;
        private readonly ITelegramData _dialogLoader;
        private readonly IOllamaMethods _ollamaMethods;

        public AnalysisFormFactory(IMessageLoader messageLoader, ISendAnalyze analyze, ITelegramData dialogLoader, IOllamaMethods ollamaMethods)
        {
            _messageLoader = messageLoader;
            _analyze = analyze;
            _dialogLoader = dialogLoader;
            _ollamaMethods = ollamaMethods;
        }

        public AnalysisForm Create(IEnumerable<ChatBase> chats, IEnumerable<UserBase> users)
        {
            return new AnalysisForm(_messageLoader, _analyze, _dialogLoader, _ollamaMethods, chats.ToList(), users.ToList());
        }
    }
}
