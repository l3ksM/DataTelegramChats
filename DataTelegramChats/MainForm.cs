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
using WTelegram;

namespace DataTelegramChats
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadTitle();
            LoadUser();

        }
        public async void LoadTitle()
        {
            try
            {

                var chats = await TelegramMethods.GetTitleDialogs();

                checkedListBox1.Items.Clear();

                foreach (var chat in chats)
                {
                    // Фильтруем только активные/не удаленные чаты
                    if (chat.IsActive)
                    {
                        checkedListBox1.Items.Add(chat);
                    }
                }

                checkedListBox1.DisplayMember = "Title";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }


        }

        public async void LoadUser()
        {
            try
            {

                var chats = await TelegramMethods.GetTitleUsers();

                checkedListBox2.Items.Clear();

                foreach (var chat in chats)
                {
                    checkedListBox2.Items.Add(chat); // Добавляем объект
                }                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            bool countChats = checkedListBox1.CheckedItems.Count > 0;
            bool countUsers = checkedListBox2.CheckedItems.Count > 0;
            ExportForm.users.Clear(); 
            ExportForm.chats.Clear();

            if (countChats || countUsers)
            {
                if (countChats)
                {
                    foreach (ChatBase chat in checkedListBox1.CheckedItems)
                    {
                        ExportForm.chats.Add(chat);
                       // TelegramMethods.ExportSelectedDialogs(chat);
                    }
                }

                if (countUsers)
                {
                    foreach (UserBase user in checkedListBox2.CheckedItems)
                    {
                        ExportForm.users.Add(user);
                        //TelegramMethods.ExportSelectedUsers(user);
                    }
                }

                ExportForm exportForm = new ExportForm();
                exportForm.ShowDialog();                                
            }


        }

        private void exitBut_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private async void analysisBut_Click(object sender, EventArgs e)
        {
            //Проверяем, есть ли выделенные элементы
            bool countChats = checkedListBox1.CheckedItems.Count > 0;
            bool countUsers = checkedListBox2.CheckedItems.Count > 0;
            AnalysisForm.users.Clear();
            AnalysisForm.chats.Clear();

            if (countChats || countUsers)
            {
                if (countChats)
                {
                    foreach (ChatBase chat in checkedListBox1.CheckedItems)
                    {
                        AnalysisForm.chats.Add(chat);
                    }
                }

                if (countUsers)
                {
                    foreach (UserBase user in checkedListBox2.CheckedItems)
                    {
                        AnalysisForm.users.Add(user);
                    }
                }

                AnalysisForm analysisForm = new AnalysisForm();
                analysisForm.ShowDialog();
            }
            /* try
             {
                 List<string> messages = new List<string>();

                 // Получение сообщений
                 foreach (ChatBase chat in checkedListBox1.CheckedItems)
                 {
                      messages = await TelegramMethods.GetRecentMessagesAsync(chat);

                     // Анализ через Ollama
                     var summary = await OllamaMetods.AnalyzeWithOllamaAsync(messages);

                     foreach (UserBase user in checkedListBox2.CheckedItems)
                     {
                         await TelegramMethods.SendSummaryAsync(user, summary);
                     }
                 }                                              
             }
             catch (Exception ex)
             {
                 MessageBox.Show($"Ошибка: {ex.Message}");
             }*/
        }
    }
}
