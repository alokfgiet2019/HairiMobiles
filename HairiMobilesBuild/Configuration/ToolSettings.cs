using System;
using System.Collections.Generic;
using System.Text;

namespace HairiMobilesBuild.Configuration
{

    public class ToolSettings
    {
        public string DotNetCommand { get; set; } = "dotnet";

        public string GitCommand { get; set; } = "git";

        public string AndroidRuntime { get; set; } = "android-arm64";

        public string TargetFramework { get; set; } = "net10.0-android";

        public bool UseNoRestore { get; set; } = false;

        public bool UseNoIncremental { get; set; } = true;

        public int ProcessTimeoutMinutes { get; set; } = 30;
    }

}
