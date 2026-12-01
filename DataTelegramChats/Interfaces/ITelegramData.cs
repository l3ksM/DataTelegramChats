using DataTelegramChats.Classes;

namespace DataTelegramChats.Interfaces
{
    public interface ITelegramData
    {
         Task<DataDialogs> LoadDialogsAsync();
    }   
}
