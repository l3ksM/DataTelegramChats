using DataTelegramChats.Interfaces;

namespace DataTelegramChats
{
    public class MainFormFactory : IMainFormFactory
    {
        private readonly ITelegramData _dialogLoader;
        private readonly IExportFormFactory _exportFactory;
        private readonly IAnalysisFormFactory _analysisFactory;

        public MainFormFactory(ITelegramData dialogLoader, IExportFormFactory exportFactory, IAnalysisFormFactory analysisFactory)
        {
            _dialogLoader = dialogLoader ?? throw new ArgumentNullException(nameof(dialogLoader));
            _exportFactory = exportFactory ?? throw new ArgumentNullException(nameof(exportFactory));
            _analysisFactory = analysisFactory ?? throw new ArgumentNullException(nameof(analysisFactory));
        }

        public MainForm Create()
        {
            return new MainForm(_dialogLoader, _exportFactory, _analysisFactory);
        }
    }
}