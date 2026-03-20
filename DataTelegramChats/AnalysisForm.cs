using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TL;

namespace DataTelegramChats
{
    public partial class AnalysisForm : Form
    {
        public static List<ChatBase> chats = new List<ChatBase>();
        public static List<UserBase> users = new List<UserBase>();
        public AnalysisForm()
        {
            InitializeComponent();
            LoadSender();
        }

        private async void LoadSender()
        {
            try
            {

                var chats = await TelegramMethods.GetTitleUsers();

                checkedListBox1.Items.Clear();

                foreach (var chat in chats)
                {
                    checkedListBox1.Items.Add(chat); // Добавляем объект
                }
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

            if (countSenders )
            {
                try
                {
                    List<string> messages = new List<string>();

                    // Получение сообщений
                    foreach (ChatBase chat in chats)
                    {
                        messages = await TelegramMethods.GetRecentMessagesAsync(chat);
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
                        // Анализ через Ollama
                        var summary = await OllamaMetods.AnalyzeWithOllamaAsync(messages);

                        foreach (UserBase senders in checkedListBox1.CheckedItems)
                        {
                            await TelegramMethods.SendSummaryAsync(senders, summary);
                        }
                    }

                    // Получение сообщений
                    foreach (UserBase user in users)
                    {
                        messages = await TelegramMethods.GetRecentMessagesFromUsersAsync(user);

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
                            
                        // Анализ через Ollama
                        var summary = await OllamaMetods.AnalyzeWithOllamaAsync(messages);

                        foreach (UserBase senders in checkedListBox1.CheckedItems)
                        {
                            await TelegramMethods.SendSummaryAsync(senders, summary);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }
    }
}
