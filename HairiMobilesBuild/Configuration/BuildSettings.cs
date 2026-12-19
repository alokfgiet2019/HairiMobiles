using System;
using System.Collections.Generic;
using System.Text;

namespace HairiMobilesBuild.Configuration
{

    public class BuildSettings
    {
        public string Configuration { get; set; } = "Release";

        public string TargetFramework { get; set; } = "net10.0-android";

        public string RuntimeIdentifier { get; set; } = "android-arm64";

        public string AppProjectName { get; set; } = "HairiMobilesApp";

        public string ApkFileName { get; set; } = "HairiMobilesApp.apk";

        public bool CreateReleaseZip { get; set; } = true;

        public bool ValidateApkAfterBuild { get; set; } = true;

        public bool StageApkAfterBuild { get; set; } = true;
    }

}
