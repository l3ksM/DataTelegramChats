using TL;

namespace DataTelegramChats.Helpers
{
    internal static class TelegramHelpers
    {
        /// <summary>
        /// Сливает пользователей из <paramref name="source"/> в <paramref name="target"/>.
        /// Если <paramref name="updateExisting"/> = true — существующие записи будут обновляться.
        /// </summary>
        public static void MergeUsers(Dictionary<long, TL.User> target, Dictionary<long, TL.User>? source, bool updateExisting = false)
        {
            if (source == null) return;

            foreach (var kv in source)
            {
                if (!target.ContainsKey(kv.Key) || updateExisting)
                    target[kv.Key] = kv.Value;
            }
        }

        /// <summary>
        /// Унифицированный разбор различных ответов historyBase: возвращает список сообщений и словарь пользователей.
        /// </summary>
        public static (List<TL.Message> messages, Dictionary<long, TL.User> users) ExtractMessagesAndUsersFromHistory(object historyBase)
        {
            var messages = new List<TL.Message>();
            var users = new Dictionary<long, TL.User>();

            switch (historyBase)
            {
                case Messages_Messages mm:
                    messages = mm.messages.OfType<TL.Message>().ToList();
                    MergeUsers(users, mm.users);
                    break;

                case Messages_ChannelMessages mcm:
                    messages = mcm.messages.OfType<TL.Message>().ToList();
                    MergeUsers(users, mcm.users);
                    break;                

                default:
                    break;
            }

            return (messages, users);
        }
    }
}
