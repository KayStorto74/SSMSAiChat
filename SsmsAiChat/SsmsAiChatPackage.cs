using Microsoft.VisualStudio.Shell;
using System;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using System.Threading;
using Task = System.Threading.Tasks.Task;

namespace SsmsAiChat
{
    [PackageRegistration(UseManagedResourcesOnly = true, AllowsBackgroundLoading = true)]
    [InstalledProductRegistration("SSMS AI Chat", "OpenAI-compatible AI chat for SSMS", "0.1.0")]
    [ProvideMenuResource("Menus.ctmenu", 1)]
    [ProvideToolWindow(typeof(AiChatToolWindow), Style = VsDockStyle.Tabbed, Window = Microsoft.VisualStudio.Shell.Interop.ToolWindowGuids.Outputwindow)]
    [ProvideOptionPage(typeof(AiChatOptionsPage), "SSMS AI Chat", "Provider", 0, 0, true)]
    [Guid(PackageGuids.PackageGuidString)]
    public sealed class SsmsAiChatPackage : AsyncPackage
    {
        internal static SsmsAiChatPackage Instance { get; private set; }

        protected override async Task InitializeAsync(CancellationToken cancellationToken, IProgress<ServiceProgressData> progress)
        {
            await JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);
            Instance = this;
            var commandService = await GetServiceAsync(typeof(IMenuCommandService)) as OleMenuCommandService;
            var menuCommandID = new CommandID(new Guid(PackageGuids.CommandSetGuidString), PackageIds.OpenChatCommand);
            var menuItem = new MenuCommand((_, __) => _ = ShowToolWindowAsync(), menuCommandID);
            commandService?.AddCommand(menuItem);
        }

        private async Task ShowToolWindowAsync()
        {
            await JoinableTaskFactory.SwitchToMainThreadAsync();
            var window = await FindToolWindowAsync(typeof(AiChatToolWindow), 0, true, DisposalToken);
            if (window?.Frame == null) throw new NotSupportedException("Cannot create SSMS AI Chat tool window.");
            Microsoft.VisualStudio.ErrorHandler.ThrowOnFailure(((Microsoft.VisualStudio.Shell.Interop.IVsWindowFrame)window.Frame).Show());
        }
    }
}
