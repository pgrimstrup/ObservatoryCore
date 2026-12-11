using Observatory.Framework.Files.Journal;

namespace StarGazer.Bridge.Events
{
    internal class DockingCancelledEventHandler : BaseEventHandler, IJournalEventHandler<DockingCancelled>
    {
        public void HandleEvent(DockingCancelled journal)
        {
            string stationName = journal.StationName + " Tower";
            if (journal.StationType == "FleetCarrier")
                if (TryGetStationName(journal.StationName, out var name))
                    stationName = name + " Flight";
            if (journal.StationName.Contains("EXT_PANEL_ColonisationShip"))
                stationName = journal.StationName.Split(';').Last().Trim() + " Flight";
            if (stationName.Contains("Orbital Construction Site:", StringComparison.OrdinalIgnoreCase))
                stationName = stationName.Replace("Orbital Construction Site:", "", StringComparison.OrdinalIgnoreCase);


            var log = new BridgeLog(journal);
            log.TitleSsml.Append("Flight Operations");
            log.DetailSsml.Append($"{stationName} has cancelled our docking request")
                .AppendEmphasis("Commander.", Framework.EmphasisType.Moderate)
                .Append("We'll need to resubmit another request if we want to dock.");

            Bridge.Instance.LogEvent(log);
        }
    }
}
