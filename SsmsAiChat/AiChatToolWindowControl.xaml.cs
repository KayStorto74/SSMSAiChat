using Microsoft.VisualStudio.Shell;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Task = System.Threading.Tasks.Task;

namespace SsmsAiChat
{
    public partial class AiChatToolWindowControl : UserControl
    {
        private readonly List<ChatMessage> _messages = new List<ChatMessage>();
        private readonly AiClient _client = new AiClient();

        public AiChatToolWindowControl()
        {
            InitializeComponent();
            Loaded += (_, __) =>
            {
                ThreadHelper.ThrowIfNotOnUIThread();
                EnsureSystemPrompt();
            };
        }

        private void EnsureSystemPrompt()
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            if (_messages.Count > 0) return;
            var options = GetOptions();
            _messages.Add(new ChatMessage("system", options.SystemPrompt ?? "You are a helpful assistant."));
        }

        private AiChatOptionsPage GetOptions()
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            return (AiChatOptionsPage)SsmsAiChatPackage.Instance?.GetDialogPage(typeof(AiChatOptionsPage))
                ?? new AiChatOptionsPage();
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            _ = SendAsync();
        }

        private async Task SendAsync()
        {
            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
            EnsureSystemPrompt();
            var prompt = PromptBox.Text?.Trim();
            if (string.IsNullOrWhiteSpace(prompt)) return;

            PromptBox.Text = string.Empty;
            SendButton.IsEnabled = false;
            Append("You", prompt);
            _messages.Add(new ChatMessage("user", prompt));

            try
            {
                var options = GetOptions();
                var answer = await _client.SendAsync(options, _messages);
                _messages.Add(new ChatMessage("assistant", answer));
                Append("AI", answer);
            }
            catch (System.Exception ex)
            {
                Append("Error", ex.Message);
            }
            finally
            {
                SendButton.IsEnabled = true;
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            _messages.Clear();
            TranscriptBox.Text = string.Empty;
            EnsureSystemPrompt();
        }

        private void Append(string who, string text)
        {
            TranscriptBox.AppendText($"{who}:\r\n{text}\r\n\r\n");
            TranscriptBox.ScrollToEnd();
        }
    }
}
