using FlappyBirdExtension;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.OLE.Interop;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.Win32;
using System;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;

namespace FlappyBirdExtension
{
    [PackageRegistration(UseManagedResourcesOnly = true, AllowsBackgroundLoading = true)]
    [ProvideMenuResource("Menus1.ctmenu", 1)]
    [InstalledProductRegistration("FlappyBirdExtension", "Plays Flappy Bird", "1.0")]
    [Guid(GameWindowPackage.PackageGuidString)]
    [SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1650:ElementDocumentationMustBeSpelledCorrectly", Justification = "pkgdef, VS and vsixmanifest are valid VS terms")]
    public sealed class GameWindowPackage : AsyncPackage
    {
        public const string PackageGuidString = "4fc7f5cc-8957-4bb8-b09c-b3128507593f";

        protected override async Task InitializeAsync(
           CancellationToken cancellationToken, IProgress<ServiceProgressData> progress)
        {
            await base.InitializeAsync(cancellationToken, progress);

            await this.JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);
            await ShowFeaturesCommand.InitializeAsync(this);

            ShowGameWindow();
        }

        private void ShowGameWindow()
        {
            GameWindow featureWindow = new GameWindow();
            featureWindow.Show();
        }
    }
}
