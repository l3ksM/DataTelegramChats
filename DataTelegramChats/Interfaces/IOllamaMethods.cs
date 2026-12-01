
namespace DataTelegramChats.Interfaces
{
    public interface IOllamaMethods
    {
        Task<string> AnalyzeWithOllamaAsync(List<string> messages);
    }   
}