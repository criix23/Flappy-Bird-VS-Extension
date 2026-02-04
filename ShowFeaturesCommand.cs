using Microsoft.VisualStudio.Debugger.Interop;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using System;
using System.ComponentModel.Design;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;

namespace FlappyBirdExtension
{
    internal sealed class ShowFeaturesCommand
    {
        public const int CommandId = 4129;

        public static readonly Guid CommandSet = new Guid("ed1b01c3-ed94-41db-ab88-daf77a749740");

        private readonly AsyncPackage package;

        private ShowFeaturesCommand(AsyncPackage package, OleMenuCommandService commandService)
        {
            //creates new menu command which executes "Execute()" on press

            this.package = package ?? throw new ArgumentNullException(nameof(package));
            commandService = commandService ?? throw new ArgumentNullException(nameof(commandService));

            var menuCommandID = new CommandID(CommandSet, CommandId);
            var menuItem = new MenuCommand(this.Execute, menuCommandID);
            commandService.AddCommand(menuItem);
        }

        public static ShowFeaturesCommand Instance
        {
            get;
            private set;
        }

        private Microsoft.VisualStudio.Shell.IAsyncServiceProvider ServiceProvider
        {
            get
            {
                return this.package;
            }
        }

        public static async Task InitializeAsync(AsyncPackage package)
        {
            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync(package.DisposalToken);

            OleMenuCommandService commandService = await package.GetServiceAsync(typeof(IMenuCommandService)) as OleMenuCommandService;
            Instance = new ShowFeaturesCommand(package, commandService);
        }

        //opens feature window
        private void Execute(object sender, EventArgs e)
        {
            var window = new GameWindow();
            window.Show();
        }
    }
}
