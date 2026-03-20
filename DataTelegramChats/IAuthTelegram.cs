using TL;

namespace DataTelegramChats
{
    public interface IAuthTelegram
    {
        Task<User> LoginAsync(string phoneNumber); // процесс входа, передаем номер
        Task SendVerificationCodeAsync(string code); // передача кода аутентификации из формы
        Task SendPasswordAsync(string password); // если есть двухфакторная аутентификация, то передаем пароль
        bool IsAuthenticated { get; } // метка, произоше вход или нет
        WTelegram.Client Client { get; } // клиент для работы
    }
}
