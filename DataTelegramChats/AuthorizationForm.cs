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
using static System.Runtime.CompilerServices.RuntimeHelpers;


namespace DataTelegramChats
{
    public partial class AuthorizationForm : Form
    {
        
        
        public AuthorizationForm()
        {
            InitializeComponent();
        }

        private async void CodeButton_Click(object sender, EventArgs e)
        {
            
            TelegramMethods.EntryCode(NumberTextBox1.Text);
            CodeTextBox2.Enabled = true;
            EntryButton.Enabled = true;

        }
       

        private void EntryButton_Click(object sender, EventArgs e)
        {
            TelegramMethods.SendCode(CodeTextBox2.Text);
        }
    }
}
