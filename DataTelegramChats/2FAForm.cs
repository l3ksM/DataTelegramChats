using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DataTelegramChats
{
    public partial class _2FAForm : Form
    {
        public _2FAForm()
        {
            InitializeComponent();
        }

        private void cancelBut_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            TelegramMethods.SendPassword(passwordTextBox.Text);
            this.Close();
        }
    }
}
