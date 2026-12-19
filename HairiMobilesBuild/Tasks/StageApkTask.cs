
using System;
using System.IO;
using System.Linq;

namespace HairiMobilesBuild.Tasks
{
    internal class StageApkTask
    {
        public void StageApk()
        {
            Console.WriteLine("Starting APK staging...");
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

            if (!Directory.Exists(appBinDirectory))
            {
                ShowError("Application build output folder was not found.");
                return;
            }

            Console.WriteLine($"Searching : {appBinDirectory}");
            Console.WriteLine();

            // First, search for signed APK files.
            string[] apkFiles = Directory.GetFiles(
                appBinDirectory,
                "*-Signed.apk",
                SearchOption.AllDirectories);

            bool signedApkFound = apkFiles.Length > 0;

            // If no signed APK is found, search for normal APK files.
            if (!signedApkFound)
            {
                apkFiles = Directory.GetFiles(
                    appBinDirectory,
                    "*.apk",
                    SearchOption.AllDirectories);
            }

            if (apkFiles.Length == 0)
            {
                ShowError(
                    "No APK file was found. Run Build Android Application first.");

                return;
            }

            // Select the latest APK.
            string sourceApk = apkFiles
                .OrderByDescending(File.GetLastWriteTime)
                .First();

            string buildProjectDirectory;

            try
            {
                buildProjectDirectory = FindBuildProjectDirectory();
            }
            catch (DirectoryNotFoundException ex)
            {
                ShowError(ex.Message);
                return;
            }

            string stagingDirectory = Path.Combine(
                buildProjectDirectory,
                "BuildOutput",
                "APK");

            string destinationPath = Path.Combine(
                stagingDirectory,
                "HairiMobilesApp.apk");

            try
            {
                Directory.CreateDirectory(stagingDirectory);

                if (Path.GetFullPath(sourceApk).Equals(
                    Path.GetFullPath(destinationPath),
                    StringComparison.OrdinalIgnoreCase))
                {
                    ShowError(
                        "Source and destination APK paths are identical.");

                    return;
                }

                File.Copy(sourceApk, destinationPath, true);

                FileInfo stagedFile = new FileInfo(destinationPath);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("APK staged successfully!");
                Console.ResetColor();

                if (signedApkFound)
                {
                    Console.WriteLine("APK Type    : Signed APK");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine(
                        "APK Type    : Normal APK (Signed filename not found)");
                    Console.ResetColor();
                }

                Console.WriteLine($"Source      : {sourceApk}");
                Console.WriteLine($"Destination : {destinationPath}");
                Console.WriteLine(
                    $"Size        : {stagedFile.Length / (1024.0 * 1024.0):F2} MB");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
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

        private string FindBuildProjectDirectory()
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

            throw new DirectoryNotFoundException(
                "HairiMobilesBuild project was not found.");
        }

        private void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Staging failed: {message}");
            Console.ResetColor();
        }
    }
}
