using DataTelegramChats.Interfaces;

namespace DataTelegramChats
{
    public partial class AuthorizationForm : Form
    {
        private readonly ITelegramClient _telegram;
        private readonly IMainFormFactory _mainFormFactory;

        public AuthorizationForm(ITelegramClient telegram, IMainFormFactory mainFormFactory)
        {
            InitializeComponent();
            _telegram = telegram ?? throw new ArgumentNullException(nameof(telegram));
            _mainFormFactory = mainFormFactory ?? throw new ArgumentNullException(nameof(mainFormFactory));
        }

        private async void CodeButton_Click(object sender, EventArgs e)
        {
            try
            {
                CodeTextBox2.Enabled = true;
                EntryButton.Enabled = true;
                CodeButton.Enabled = false;
                var user = await _telegram.AuthenticateAsync(NumberTextBox1.Text);
                MessageBox.Show($"Вы вошли как {user.first_name}");

                // Создаём MainForm через фабрику — зависимости видимы через конструктор фабрики
                var mainForm = _mainFormFactory.Create();
                mainForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка аутентификации: {ex.Message}");
            }
        }

        private void EntryButton_Click(object sender, EventArgs e)
        {
            _telegram.SubmitVerificationCode(CodeTextBox2.Text);
        }
    }
}
