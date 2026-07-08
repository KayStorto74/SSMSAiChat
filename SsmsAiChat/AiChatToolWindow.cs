using Microsoft.VisualStudio.Shell;
using System;
using System.Runtime.InteropServices;

namespace SsmsAiChat
{
    [Guid(PackageGuids.ToolWindowGuidString)]
    public class AiChatToolWindow : ToolWindowPane
    {
        public AiChatToolWindow() : base(null)
        {
            Caption = "SSMS AI Chat";
            Content = new AiChatToolWindowControl();
        }
    }
}
