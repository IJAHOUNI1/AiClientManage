using System;
using System.Collections.Generic;       
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;           
using Microsoft.Extensions.Configuration; 


namespace AiClientManager.Services
{
    public class GeminiAnalysisService
    {
        private readonly string _apiKey;

        public GeminiAnalysisService(IConfiguration config)
        {
            _apiKey = config["Gemini:ApiKey"]!;
        }

        public async Task<(string priority, string summary, List<string> keywords)> AnalyzeAsync(string notes)
        {
            if (string.IsNullOrWhiteSpace(notes))
                return ("Low", "No notes provided", new List<string>());

            var prompt = $"""
Analyze the following client notes and return:
Priority (High/Medium/Low),
Summary,
Keywords (comma separated).

Notes:
{notes}
""";

            var body = new
            {
                contents = new[]
                {
                    new {
                        parts = new[] {
                            new { text = prompt }
                        }
                    }
                }
            };

            var json = JsonSerializer.Serialize(body);
            var http = new HttpClient();

            var response = await http.PostAsync(
                $"https://generativelanguage.googleapis.com/v1beta/models/gemini-pro:generateContent?key={_apiKey}",
                new StringContent(json, Encoding.UTF8, "application/json")
            );

            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return ("Medium", "AI unavailable", new List<string>());

            var textOutput =
                JsonDocument.Parse(responseText)
                .RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? "";

            return ParseResult(textOutput);
        }

        private (string, string, List<string>) ParseResult(string text)
        {
            var priority = text.Contains("High") ? "High"
                          : text.Contains("Low") ? "Low"
                          : "Medium";

            var lines = text.Split('\n');
            var summary = lines.FirstOrDefault() ?? "N/A";

            var keywords = lines
                .Where(l => l.Contains(","))
                .SelectMany(l => l.Split(','))
                .Select(k => k.Trim())
                .Where(k => !string.IsNullOrEmpty(k))
                .Distinct()
                .ToList();

            return (priority, summary, keywords);
        }
    }
}
