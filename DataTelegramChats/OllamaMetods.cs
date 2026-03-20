using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTelegramChats
{
    public class OllamaMetods
    {
        public static async Task<string> AnalyzeWithOllamaAsync(List<string> messages)
        {
            using var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("http://localhost:11434");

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
                prompt = prompt,
                stream = false
            });

            var content = new StringContent(requestBody, System.Text.Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync("/api/generate", content);
            var responseText = await response.Content.ReadAsStringAsync();

            dynamic result = JsonConvert.DeserializeObject(responseText);
            return result.response;
        }
    }
}
