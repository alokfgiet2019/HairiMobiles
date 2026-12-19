using System;
using System.Collections.Generic;
using System.Text;

namespace HairiMobilesBuild.Core
{

    public class BuildContext
    {
        public string SolutionDirectory { get; set; } = string.Empty;

        public string AppProjectDirectory { get; set; } = string.Empty;

        public string BuildProjectDirectory { get; set; } = string.Empty;

        public string BuildOutputDirectory { get; set; } = string.Empty;

        public string ApkOutputDirectory { get; set; } = string.Empty;

        public string ReleaseOutputDirectory { get; set; } = string.Empty;

        public string Configuration { get; set; } = "Release";

        public string TargetFramework { get; set; } = "net10.0-android";

        public string RuntimeIdentifier { get; set; } = "android-arm64";

        public DateTime BuildStartedAt { get; set; } = DateTime.Now;
    }

}
