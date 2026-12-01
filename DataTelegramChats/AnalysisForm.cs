using DataTelegramChats.Classes;
using DataTelegramChats.Interfaces;
using TL;

namespace DataTelegramChats
{
    public partial class AnalysisForm : Form
    {
        private List<ChatBase> _chats = new List<ChatBase>();
        private List<UserBase> _users = new List<UserBase>();
        private IMessageLoader _messageLoader;
        private ISendAnalyze _sendAnalyze;
        private ITelegramData _dialogLoader;
        private IOllamaMethods _ollamaMethods;
        private DataDialogs _loadedData;

        public AnalysisForm(IMessageLoader messageLoader, ISendAnalyze sendAnalyze, ITelegramData dialogLoader, IOllamaMethods ollamaMethods, List<ChatBase> chats, List<UserBase> users)
        {
            InitializeComponent();
            _messageLoader = messageLoader;
            _sendAnalyze = sendAnalyze;
            _dialogLoader = dialogLoader;
            _ollamaMethods = ollamaMethods;
            _chats = chats;
            _users = users;
        }


        private void UpdateUserList(List<UserBase> users)
        {
            checkedListBox1.Items.Clear();

            foreach (var user in users)
            {
                if (user.IsActive)
                    // Добавляем пользователя в список с состоянием «не отмечен»
                    checkedListBox1.Items.Add(user);
            }
        }

        private async Task LoadSender()
        {
            try
            {
                _loadedData = await _dialogLoader.LoadDialogsAsync();
                UpdateUserList(_loadedData.Users);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }
        private void cancelBut_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void acceptBut_Click(object sender, EventArgs e)
        {
            bool countSenders = checkedListBox1.CheckedItems.Count > 0;

            if (countSenders)
            {
                try
                {
                    List<string> messages = new List<string>();

                    // Получение сообщений
                    foreach (ChatBase chat in _chats)
                    {
                        messages = await _messageLoader.GetRecentMessagesAsync(chat);
                        if (messages.Count == 0)
                        {
                            MessageBox.Show(
                                "За последние 24 часа в этом чате не найдено сообщений.",
                                "Информация",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                                );
                            break;
                        }
                        // Анализ через Ollama (через DI)
                        var summary = await _ollamaMethods.AnalyzeWithOllamaAsync(messages);

                        foreach (UserBase senders in checkedListBox1.CheckedItems)
                        {
                            await _sendAnalyze.SendSummaryAsync(senders, summary);
                        }
                    }

                    // Получение сообщений для пользователей
                    foreach (UserBase user in _users)
                    {
                        messages = await _messageLoader.GetRecentMessagesAsync(user);

                        if (messages.Count == 0)
                        {
                            MessageBox.Show(
                                "За последние 24 часа в этом чате не найдено сообщений.",
                                "Информация",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                                );
                            break;
                        }

                        // Анализ через Ollama (через DI)
                        var summary = await _ollamaMethods.AnalyzeWithOllamaAsync(messages);

                        foreach (UserBase senders in checkedListBox1.CheckedItems)
                        {
                            await _sendAnalyze.SendSummaryAsync(senders, summary);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private async void AnalysisForm_Load(object sender, EventArgs e)
        {
            await LoadSender();
        }
    }
}
