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
    public partial class ExportForm : Form
    {
        public static List<ChatBase> chats = new List<ChatBase>();
        public static List<UserBase> users = new List<UserBase>();

        public ExportForm()
        {
            InitializeComponent();
            limitComboBox.SelectedIndex = 1;

        }

        private void cancelBut_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ExportForm_Load(object sender, EventArgs e)
        {

        }

        private void acceptBut_Click(object sender, EventArgs e)
        {
            int limit = Convert.ToInt32(limitComboBox.Text);
            
            foreach (ChatBase chat in chats)
            {
                TelegramMethods.ExportSelectedDialogs(chat, limit);
            }

            foreach (UserBase user in users)
            {

                TelegramMethods.ExportSelectedUsers(user, limit);
            }
        }
    }
}
