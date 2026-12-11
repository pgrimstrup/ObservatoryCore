using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Threading;
using StarGazer.Framework.Interfaces;

namespace StarGazer.Main.Services
{
    internal class MainFormDispatcher : IMainFormDispatcher
    {
        public void Run(Action action)
        {
            Dispatcher.UIThread.Invoke(action);
        }

        public async Task RunAsync(Action action)
        {
            await Dispatcher.UIThread.InvokeAsync(action);
        }
    }
}
