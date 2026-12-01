using System.Text;
using DataTelegramChats.Properties;
using DataTelegramChats.Interfaces;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;

namespace DataTelegramChats.Classes
{
    public class OllamaMethods : IOllamaMethods
    {
        private readonly HttpClient _client;
        public OllamaMethods(HttpClient client)
        {
            _client = client;
        }
        public async Task<string> AnalyzeWithOllamaAsync(List<string> messages)
        {
            // Используем инжектированный HttpClient (_client). Не создаём new HttpClient() здесь.
            var prompt = $@"Проанализируй следующие сообщения за последние 24 часа и составь краткую сводку:
{string.Join("\n", messages.Take(100))}

Выдели:
1. Основные темы (3–5 пунктов).
2. Тональность (позитивная/негативная/нейтральная), процентное соотношение.
3. Самые частые слова (топ‑5).
4. Краткие выводы (1–2 предложения).
5. Точный текст последнего сообщения.

Ответ на русском языке в формате Markdown.";

            var requestBody = JsonConvert.SerializeObject(new
            {
                model = "mistral:7b-instruct-q4_K_M",
                prompt,
                stream = false
            });

            using var content = new StringContent(requestBody, Encoding.UTF8, "application/json");
            using var response = await _client.PostAsync("/api/generate", content);
            response.EnsureSuccessStatusCode();

            var responseText = await response.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(responseText);
            return result.response;
        }
    }
}
