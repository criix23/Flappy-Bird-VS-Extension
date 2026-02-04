using Microsoft.VisualStudio.Shell;
using System;
using System.ComponentModel.Design;
using System.Threading.Tasks;
using System.Windows;
using Task = System.Threading.Tasks.Task;

namespace FeaturePopup
{
    internal sealed class ShowFeatureWindowCommand
    {
        public const int CommandId = 0x0100;
        public static readonly Guid CommandSet = new Guid("5fcab6fb-74c3-4416-8c14-98eae53343ec");

        private readonly AsyncPackage package;

        private ShowFeatureWindowCommand(AsyncPackage package, OleMenuCommandService commandService)
        {
            this.package = package;

            var menuCommand = new MenuCommand(Execute, new CommandID(CommandSet, CommandId));
            commandService.AddCommand(menuCommand);
        }

        public static async Task InitializeAsync(AsyncPackage package)
        {
            var commandService = await package.GetServiceAsync(typeof(IMenuCommandService)) as OleMenuCommandService;
            new ShowFeatureWindowCommand(package, commandService);
        }

        private void Execute(object sender, EventArgs e)
        {
            
        }
    }
}
