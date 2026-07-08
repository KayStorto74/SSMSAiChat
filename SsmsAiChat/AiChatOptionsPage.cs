using Microsoft.VisualStudio.Shell;
using System.ComponentModel;

namespace SsmsAiChat
{
    public class AiChatOptionsPage : DialogPage
    {
        [Category("Provider")]
        [DisplayName("Endpoint URL")]
        [Description("OpenAI-compatible chat completions endpoint. Examples: https://api.openai.com/v1/chat/completions or http://localhost:11434/v1/chat/completions")]
        public string EndpointUrl { get; set; } = "https://api.openai.com/v1/chat/completions";

        [Category("Provider")]
        [DisplayName("API Key")]
        [PasswordPropertyText(true)]
        public string ApiKey { get; set; } = "";

        [Category("Provider")]
        [DisplayName("Model")]
        public string Model { get; set; } = "gpt-4.1-mini";

        [Category("Prompt")]
        [DisplayName("System Prompt")]
        public string SystemPrompt { get; set; } = "You are a SQL Server expert. Answer in German unless asked otherwise. Prefer T-SQL for SQL Server and be precise.";
    }
}
