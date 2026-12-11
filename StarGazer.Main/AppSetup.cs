using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Observatory.Framework.Interfaces;
using StarGazer.Framework.Interfaces;
using StarGazer.Main.Services;
using StarGazer.Main.ViewModels;
using StarGazer.Plugins;

namespace StarGazer.Main
{
    public static class AppSetup
    {
        public static IServiceCollection ConfigureServices()
        {
            IServiceCollection builder = new ServiceCollection();

            builder.AddLogging(logging => {
#if DEBUG
                logging.SetMinimumLevel(LogLevel.Debug);
                logging.AddDebugLogging();
#else
                logging.SetMinimumLevel(LogLevel.Information);
#endif
                logging.AddFileLogging(options => {
                    options.FileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Star Gazer", "Logs", "observatory.log");
                    options.RolloverCount = 10;
                    options.DailyRollover = true;
                });
            });

            builder.AddSingleton<IAppSettings>(services => {
                var settings = new AppSettings();
                Task.Run(async () => await settings.LoadSettings()).GetAwaiter().GetResult();
                return settings;
            });

            builder.AddSingleton<IStarGazerCore, StarGazerCore>();
            builder.AddSingleton<IObservatoryCore>(services => services.GetRequiredService<IStarGazerCore>());
            builder.AddSingleton<ILogMonitor, LogMonitor>();
            builder.AddSingleton<IMainFormDispatcher, MainFormDispatcher>();
            builder.AddSingleton<IVoiceNotificationQueue, VoiceNotificationQueue>();
            builder.AddSingleton<IVisualNotificationQueue, VisualNotificationQueue> ();
            builder.AddSingleton<IAudioPlayback, NAudioService>();
            builder.AddTransient<IPluginsList, PluginsList>();

            builder.AddSingleton<PluginManager>();
            builder.AddSingleton<HttpClient>();

            builder.AddSingleton<MainViewModel>();
            builder.AddTransient<SettingsViewModel>();

            return builder;
        }
    }
}
