using TL;

namespace DataTelegramChats.Interfaces
{
    public interface ITelegramClient
    {
        Task<User> AuthenticateAsync(string phoneNumber); //авторизация
        void SubmitVerificationCode(string code); // отправка кода
        void SubmitPassword(string password); // отправка пароля
        
        Task<Messages_Dialogs> GetAllDialogsAsync(); // подгрузка диалогов

        WTelegram.Client GetClient();
    }
}
