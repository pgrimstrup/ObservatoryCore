using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Synthesis;
using System.Text;
using System.Text.Json.Serialization;
using StarGazer.Framework.Interfaces;

namespace StarGazer.Main.ViewModels
{
    public class SettingsViewModel : ViewModelBase
    {
        IAppSettings _settings;
        Lazy<IEnumerable<string>> _inbuiltVoiceNames;

        public string AppTheme 
        {
            get => _settings.AppTheme;
            set => SetProperty(AppTheme, value, x => _settings.AppTheme = x);
        } 

        public string JournalFolder
        {
            get => _settings.JournalFolder;
            set => SetProperty(JournalFolder, value, x => _settings.JournalFolder = x);
        }


        public bool AllowUnsigned
        {
            get => _settings.AllowUnsigned;
            set => SetProperty(AllowUnsigned, value, x => _settings.AllowUnsigned = x);
        }


        public WindowBounds MainWindowBounds
        {
            get => _settings.MainWindowBounds;
            set => SetProperty(MainWindowBounds, value, x => _settings.MainWindowBounds = x);
        }


        public bool StartMonitor
        {
            get => _settings.StartMonitor;
            set => SetProperty(StartMonitor, value, x => _settings.StartMonitor= x);
        }


        public string ExportFolder
        {
            get => _settings.ExportFolder;
            set => SetProperty(ExportFolder, value, x => _settings.ExportFolder = x);
        }


        public bool StartReadAll
        {
            get => _settings.StartReadAll;
            set => SetProperty(StartReadAll, value, x => _settings.StartReadAll = x);
        }


        public string ExportStyle
        {
            get => _settings.ExportStyle;
            set => SetProperty(ExportStyle, value, x => _settings.ExportStyle= x);
        }


        public bool InbuiltVoiceEnabled
        {
            get => _settings.InbuiltVoiceEnabled;
            set => SetProperty(InbuiltVoiceEnabled, value, x => _settings.InbuiltVoiceEnabled= x);
        }

        public int VoiceVolume
        {
            get => _settings.VoiceVolume;
            set => SetProperty(VoiceVolume, value, x => _settings.VoiceVolume= x);
        }

        public int VoiceRate
        {
            get => _settings.VoiceRate;
            set => SetProperty(VoiceRate, value, x => _settings.VoiceRate= x);
        }

        public string VoiceName
        {
            get => _settings.VoiceName;
            set => SetProperty(VoiceName, value, x => _settings.VoiceName= x);
        }

        public string GoogleTextToSpeechApiKey
        {
            get => _settings.GoogleTextToSpeechApiKey;
            set => SetProperty(GoogleTextToSpeechApiKey, value, x => _settings.GoogleTextToSpeechApiKey= x);
        }

        public string AzureTextToSpeechApiKey
        {
            get => _settings.AzureTextToSpeechApiKey;
            set => SetProperty(AzureTextToSpeechApiKey, value, x => _settings.AzureTextToSpeechApiKey= x);
        }

        public bool VoiceWelcomeMessage
        {
            get => _settings.VoiceWelcomeMessage;
            set => SetProperty(VoiceWelcomeMessage, value, x => _settings.VoiceWelcomeMessage = x);
        }


        public bool InbuiltPopupsEnabled
        {
            get => _settings.InbuiltPopupsEnabled;
            set => SetProperty(InbuiltPopupsEnabled, value, x => _settings.InbuiltPopupsEnabled= x);
        }


        public Dictionary<string, double> GridFontSizes { get; set; } = new Dictionary<string, double>();

        public IEnumerable<string> InbuiltVoiceNames 
        { 
            get => _inbuiltVoiceNames.Value; 
        }

        [JsonIgnore]
        public string CoreVersion
        {
            get => typeof(StarGazerCore).Assembly.GetName().Version?.ToString() ?? "0.0.0";
        }

        public SettingsViewModel(IAppSettings settings)
        {
            _settings = settings;
            _inbuiltVoiceNames = new Lazy<IEnumerable<string>>(GetInbuiltVoiceNames);
        }

        private IEnumerable<string> GetInbuiltVoiceNames()
        {
            using var speech = new SpeechSynthesizer();
            return speech.GetInstalledVoices().Select(v => v.VoiceInfo.Name).ToList();
        }

    }
}
