using AWSDeploymentAssistant.Properties;
using System;
using System.IO;

namespace AWSDeploymentAssistant
{
    /// <summary>
    /// Resolves the log and temp folders from settings. An empty setting means the
    /// per-user default for the current OS; environment variables (%TEMP%) are expanded.
    /// </summary>
    public static class AppPaths
    {
        private const string FolderName = "AWS Deployment Assistant";

        public static string LogFolderPath
        {
            get { return Resolve(Settings.Default.LogFolderPath, DefaultLogFolderPath); }
        }

        public static string TempFolderPath
        {
            get { return Resolve(Settings.Default.TempFolderPath, DefaultTempFolderPath); }
        }

        /// <summary>Local application data (temp folder if there is none), then "AWS Deployment Assistant/logs".</summary>
        public static string DefaultLogFolderPath
        {
            get {
                string root = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

                if (string.IsNullOrEmpty(root)) {
                    root = Path.GetTempPath();
                }

                return Path.Combine(root, FolderName, "logs");
            }
        }

        /// <summary>The system temp folder, then "AWS Deployment Assistant".</summary>
        public static string DefaultTempFolderPath
        {
            get { return Path.Combine(Path.GetTempPath(), FolderName); }
        }

        public static string Resolve(string configured, string fallback)
        {
            if (string.IsNullOrWhiteSpace(configured)) {
                return fallback;
            }

            return Environment.ExpandEnvironmentVariables(configured.Trim());
        }
    }
}
