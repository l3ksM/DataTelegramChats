using DataTelegramChats.Classes;
using DataTelegramChats.Interfaces;
using TL;

namespace DataTelegramChats
{
    public partial class MainForm : Form
    {
        private readonly ITelegramData _dialogLoader;
        private readonly IExportFormFactory _exportFactory;
        private readonly IAnalysisFormFactory _analysisFactory;
        private DataDialogs _loadedData;

        public MainForm(ITelegramData dialogLoader,
                        IExportFormFactory exportFactory,
                        IAnalysisFormFactory analysisFactory)
        {
            InitializeComponent();
            _dialogLoader = dialogLoader ?? throw new ArgumentNullException(nameof(dialogLoader));
            _exportFactory = exportFactory ?? throw new ArgumentNullException(nameof(exportFactory));
            _analysisFactory = analysisFactory ?? throw new ArgumentNullException(nameof(analysisFactory));
            this.Load += MainForm_Load;
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            var selectedChats = checkedListBox1.CheckedItems.OfType<ChatBase>().ToList();
            var selectedUsers = checkedListBox2.CheckedItems.OfType<UserBase>().ToList();

            if (!selectedChats.Any() && !selectedUsers.Any()) return;

            using var exportForm = _exportFactory.Create(selectedChats, selectedUsers);
            exportForm.ShowDialog(this);
        }

        private void exitBut_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void analysisBut_Click(object sender, EventArgs e)
        {
            var selectedChats = checkedListBox1.CheckedItems.OfType<ChatBase>().ToList();
            var selectedUsers = checkedListBox2.CheckedItems.OfType<UserBase>().ToList();

            if (!selectedChats.Any() && !selectedUsers.Any()) return;

            using var analysisForm = _analysisFactory.Create(selectedChats, selectedUsers);
            analysisForm.ShowDialog(this);
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await LoadDialogsAsync();
        }

        private async Task LoadDialogsAsync()
        {
            try
            {
                ShowLoadingIndicator(true);
                _loadedData = await _dialogLoader.LoadDialogsAsync();
                UpdateChatList(_loadedData.Chats);
                UpdateUserList(_loadedData.Users);
                MessageBox.Show($"Загружено: {_loadedData.Chats.Count} чатов, {_loadedData.Users.Count} пользователей. Всего: {_loadedData.TotalCount} элементов");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
            finally
            {
                ShowLoadingIndicator(false);
            }
        }

        private void UpdateChatList(List<ChatBase> chats)
        {
            checkedListBox1.Items.Clear();
            checkedListBox1.DisplayMember = "Title";
            foreach (var chat in chats)
            {
                if (chat.IsActive)
                    checkedListBox1.Items.Add(chat);
            }
            statusLabel.Text = $"Чаты: {checkedListBox1.Items.Count} элементов";
        }

        private void UpdateUserList(List<UserBase> users)
        {
            checkedListBox2.Items.Clear();
            foreach (var user in users)
            {
                if (user.IsActive)
                    checkedListBox2.Items.Add(user);
            }
        }

        private void ShowLoadingIndicator(bool show)
        {
            if (show)
            {
                this.Cursor = Cursors.WaitCursor;
                statusLabel.Text = "Загрузка диалогов...";
            }
            else
            {
                this.Cursor = Cursors.Default;
                statusLabel.Text = $"Готово. Всего элементов: {_loadedData?.TotalCount ?? 0}";
            }
        }
    }
}
