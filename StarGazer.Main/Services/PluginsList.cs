using System;
using System.Collections.Generic;
using System.Text;
using StarGazer.Framework.Interfaces;

namespace StarGazer.Main.Services;

internal class PluginsList : IPluginsList
{
    public IDictionary<string, string> Plugins => new Dictionary<string, string> {
        { "Bridge", "StarGazer.Bridge.Bridge, StarGazer.Bridge" },
        { "Explorer", "StarGazer.Explorer.ExplorerWorker, StarGazer.Explorer" },
        { "Herald", "StarGazer.Herald.HeraldNotifier, StarGazer.Herald" },
        { "Colonization", "StarGazer.Colonization.ColonizationWorker, StarGazer.Colonization" }
    };
}
