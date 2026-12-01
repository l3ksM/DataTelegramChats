
namespace DataTelegramChats
{
    public partial class _2FAForm : Form
    {
        public string Password { get; private set; }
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
            Password = passwordTextBox.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Метод для получения введённого пароля
        public string GetPassword()
        {
            return Password;
        }
    }
}
