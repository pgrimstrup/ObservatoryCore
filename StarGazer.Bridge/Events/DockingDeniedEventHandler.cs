using Observatory.Framework.Files.Journal;
using Observatory.Framework.Files.ParameterTypes;
using StarGazer.Framework;

namespace StarGazer.Bridge.Events
{
    internal class DockingDeniedEventHandler : BaseEventHandler, IJournalEventHandler<DockingDenied>
    {
        public void HandleEvent(DockingDenied journal)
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
            log.DetailSsml.Append($"{stationName} has denied our docking request.");

            switch (journal.Reason)
            {
                case Reason.TooLarge:
                    log.DetailSsml.Append("Our ship is too large for their landing pads")
                        .AppendEmphasis("Commander.", EmphasisType.Moderate);
                    break;
                case Reason.Offences:
                    log.DetailSsml.Append("Apparently we have outstanding offences against them")
                        .AppendEmphasis("Commander.", EmphasisType.Moderate)
                        .Append("We might want to rectify that first.");
                    break;
                case Reason.DockOffline:
                    log.DetailSsml.Append("Their docking system is offline")
                        .AppendEmphasis("Commander.", EmphasisType.Moderate)
                        .Append("We may have to do this one manually.");
                    break;
                case Reason.ActiveFighter:
                    log.DetailSsml.Append("We have an active fighter in flight")
                        .AppendEmphasis("Commander.", EmphasisType.Moderate)
                        .Append("We better bring them back on board first.");
                    break;
                case Reason.Distance:
                    log.DetailSsml.Append("We made the request a bit early")
                        .AppendEmphasis("Commander.", EmphasisType.Moderate)
                        .Append("Let's close to within 7.5 kilometers and try to resubmit.");
                    break;
                case Reason.NoSpace:
                    log.DetailSsml.Append("Sorry")
                        .AppendEmphasis("Commander.", EmphasisType.Moderate)
                        .Append("No room at the inn. All landing pads are occupied.");
                    break;
                case Reason.RestrictedAccess:
                    log.DetailSsml.Append("Looks like access is restricted")
                        .AppendEmphasis("Commander.", EmphasisType.Moderate);
                    break;
                default:
                    log.DetailSsml.Append("No specific reason given. Guess they don't like us")
                        .AppendEmphasis("Commander.", EmphasisType.Moderate);
                    break;
            }

            Bridge.Instance.LogEvent(log);
        }
    }
}
