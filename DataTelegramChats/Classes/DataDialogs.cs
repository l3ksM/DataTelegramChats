using TL;

namespace DataTelegramChats.Classes
{
    public class DataDialogs
    {
        /// <summary>
        /// Список чатов (группы, каналы, супергруппы)
        /// </summary>
        public List<ChatBase> Chats { get; set; } = new List<ChatBase>();

        /// <summary>
        /// Список пользователей (контакты, участники чатов)
        /// </summary>
        public List<UserBase> Users { get; set; } = new List<UserBase>();

        //gitcheck

        /// <summary>
        /// Общее количество элементов (для статистики)
        /// </summary>
        public int TotalCount => Chats.Count + Users.Count;
    }
}
