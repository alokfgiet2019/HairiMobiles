
using System;
using System.IO;
using System.Linq;

namespace HairiMobilesBuild.Tasks
{
    internal class ValidateBuildTask
    {
        public void ValidateApk()
        {
            Console.WriteLine("Starting APK validation...");
            Console.WriteLine();

            string? appProjectDirectory = FindAppProjectDirectory();

            if (appProjectDirectory == null)
            {
                ShowError("HairiMobilesApp project was not found.");
                return;
            }

            string appBinDirectory = Path.Combine(
                appProjectDirectory,
                "bin");

            string[] apkFiles = Array.Empty<string>();

            // Search all build configurations and Android output folders.
            if (Directory.Exists(appBinDirectory))
            {
                apkFiles = Directory.GetFiles(
                    appBinDirectory,
                    "*.apk",
                    SearchOption.AllDirectories);
            }

            // If build output APK is unavailable, check staged APK.
            if (apkFiles.Length == 0)
            {
                string? buildProjectDirectory =
                    FindBuildProjectDirectory();

                if (buildProjectDirectory != null)
                {
                    string stagedApk = Path.Combine(
                        buildProjectDirectory,
                        "BuildOutput",
                        "APK",
                        "HairiMobilesApp.apk");

                    if (File.Exists(stagedApk))
                    {
                        apkFiles = new[] { stagedApk };

                        Console.WriteLine(
                            "Using previously staged APK.");
                        Console.WriteLine();
                    }
                }
            }

            if (apkFiles.Length == 0)
            {
                ShowError(
                    "No APK found. Please run Build Android Application first.");

                return;
            }

            // Show signed APK first when available.
            apkFiles = apkFiles
                .OrderByDescending(file =>
                    Path.GetFileName(file).Contains(
                        "-Signed.apk",
                        StringComparison.OrdinalIgnoreCase))
                .ToArray();

            foreach (string apkFile in apkFiles)
            {
                FileInfo fileInfo = new FileInfo(apkFile);

                if (fileInfo.Length == 0)
                {
                    ShowError($"APK file is empty: {fileInfo.Name}");
                    continue;
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("APK validation successful!");
                Console.ResetColor();

                Console.WriteLine($"File Name : {fileInfo.Name}");
                Console.WriteLine(
                    $"File Size : {fileInfo.Length / (1024.0 * 1024.0):F2} MB");

                Console.WriteLine($"File Path : {fileInfo.FullName}");
                Console.WriteLine();
            }
        }

        private string? FindAppProjectDirectory()
        {
            DirectoryInfo? directory =
                new DirectoryInfo(AppContext.BaseDirectory);

            while (directory != null)
            {
                string projectPath = Path.Combine(
                    directory.FullName,
                    "HairiMobilesApp",
                    "HairiMobilesApp.csproj");

                if (File.Exists(projectPath))
                {
                    return Path.GetDirectoryName(projectPath);
                }

                directory = directory.Parent;
            }

            return null;
        }

        private string? FindBuildProjectDirectory()
        {
            DirectoryInfo? directory =
                new DirectoryInfo(AppContext.BaseDirectory);

            while (directory != null)
            {
                string projectPath = Path.Combine(
                    directory.FullName,
                    "HairiMobilesBuild.csproj");

                if (File.Exists(projectPath))
                {
                    return directory.FullName;
                }

                directory = directory.Parent;
            }

            return null;
        }

        private void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Validation failed: {message}");
            Console.ResetColor();
        }
    }
}
