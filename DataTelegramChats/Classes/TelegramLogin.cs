using DataTelegramChats.Interfaces;
using TL;
using DataTelegramChats.Properties;

namespace DataTelegramChats.Classes
{
    public class TelegramLogin : ITelegramClient
    {
        private readonly WTelegram.Client _client;
        private string _currentPhoneNumber;
        private string api_id = Resources.api_id;
        private string api_hash = Resources.api_hash;

        // TaskCompletionSource для обработки кода подтверждения и пароля
        private TaskCompletionSource<string> _codeReady;
        private TaskCompletionSource<string> _passwordReady;

        public TelegramLogin()
        {
            _client = new WTelegram.Client(GetConfig);
        }

        async Task<User> ITelegramClient.AuthenticateAsync(string phoneNumber)
        {
            _currentPhoneNumber = phoneNumber;
            var user = await _client.LoginUserIfNeeded();
            return user;
        }

        void ITelegramClient.SubmitVerificationCode(string code)
        {
            _codeReady?.SetResult(code);
        }

        void ITelegramClient.SubmitPassword(string password)
        {
            _passwordReady?.SetResult(password);
        }

        async Task<Messages_Dialogs> ITelegramClient.GetAllDialogsAsync()
        {
            return await _client.Messages_GetAllDialogs();
        }

        /// <summary>
        /// ОБЪЯСНЕНИЕ: В текущей реализации синхронные ожидания для кода подтверждения и пароля используются из-за ограничений WTelegram.Client.
        /// WTelegram.Client ожидает синхронную функцию конфигурации `Func<string,string>`:
        /// библиотека вызывает этот callback синхронно при выполнении логина и не поддерживает
        /// асинхронный `Func<string, Task<string>>`. Поэтому здесь используется синхронное ожидание
        /// результата Task (._codeReady.Task.Result / _passwordReady.Task.Result).        
        /// Если требуется полностью асинхронный поток конфигурации — это невозможно в v4.4.1 без изменения
        /// библиотеки, поэтому текущая синхронная схема с соответствующими предосторожностями является приемлемой.
        /// </summary>
        private string GetConfig(string what)
        {
            switch (what)
            {
                case "api_id": return api_id;
                case "api_hash": return api_hash;
                case "phone_number": return _currentPhoneNumber;
                case "verification_code":
                    _codeReady = new TaskCompletionSource<string>();
                    return _codeReady.Task.Result;
                case "password":
                    _passwordReady = new TaskCompletionSource<string>();
                    // Создаём и показываем форму 2FA
                    var form = new _2FAForm();
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        // Получаем пароль из формы
                        var password = form.GetPassword();
                        _passwordReady.SetResult(password);
                    }
                    else
                    {
                        _passwordReady.SetResult(null);
                    }

                    return _passwordReady.Task.Result;
                default: return null;
            }
        }

        public WTelegram.Client GetClient() => _client;
    }
}
