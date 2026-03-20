using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTelegramChats
{
    public class AuthTelegram : IAuthTelegram
    {
        private readonly int _apiId;
        private readonly string _apiHash;
        private WTelegram.Client _client;
        private TaskCompletionSource<string> _codeReady;
        private TaskCompletionSource<string> _passwordReady;
        private _2FAForm _passwordForm;

        // Конструктор — принимает ключи при создании объекта, вынесли их отдельно для безопасности
        public TelegramAuthService(int apiId, string apiHash)
        {
            _apiId = apiId;
            _apiHash = apiHash;
        }
    }
}
