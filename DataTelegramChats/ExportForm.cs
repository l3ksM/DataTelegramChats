using DataTelegramChats.Interfaces;
using TL;

namespace DataTelegramChats
{
    public partial class ExportForm : Form
    {
        private readonly List<ChatBase> _chats;
        private readonly List<UserBase> _users;
        private readonly IMessageExport _messageExport;

        public ExportForm(IMessageExport messageExport, List<ChatBase> chats, List<UserBase> users)
        {
            InitializeComponent();
            _messageExport = messageExport ?? throw new ArgumentNullException(nameof(messageExport));
            _chats = chats ?? new List<ChatBase>();
            _users = users ?? new List<UserBase>();
            limitComboBox.SelectedIndex = 1;
        }
        private void cancelBut_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void acceptBut_Click(object sender, EventArgs e)
        {
            acceptBut.Enabled = false;
            try
            {
                string selectedFormat = "TXT";
                if (JSONRadioButton.Checked) 
                    selectedFormat = "JSON";
                else if (DataBaseRadioButton.Checked) 
                    selectedFormat = "SQL";

                int limit = Convert.ToInt32(limitComboBox.Text);

                foreach (var chat in _chats)
                    await _messageExport.SaveMessagesAsync(chat, limit, selectedFormat);

                foreach (var user in _users)
                    await _messageExport.SaveMessagesAsync(user, limit, selectedFormat);

                MessageBox.Show("Готово!");
            }
            catch (Exception ex) 
            { 
                MessageBox.Show(ex.Message); 
            }
            finally 
            { 
                acceptBut.Enabled = true; 
            }            
        }
    }
}
