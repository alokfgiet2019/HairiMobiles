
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

            string androidOutputDirectory = Path.Combine(
                appProjectDirectory,
                "bin",
                "Debug",
                "net10.0-android");

            if (!Directory.Exists(androidOutputDirectory))
            {
                ShowError(
                    $"Android build output directory was not found: {androidOutputDirectory}");

                return;
            }

            Console.WriteLine($"Searching : {androidOutputDirectory}");
            Console.WriteLine();

            // Search recursively for signed APK files.
            string[] signedApkFiles = Directory.GetFiles(
                androidOutputDirectory,
                "*-Signed.apk",
                SearchOption.AllDirectories);

            if (signedApkFiles.Length == 0)
            {
                ShowError(
                    "Signed APK was not found. Run Build Android Application first.");

                return;
            }

            // Select the most recently modified signed APK.
            string sourceApk = signedApkFiles
                .OrderByDescending(file => File.GetLastWriteTime(file))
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

                // Avoid copying a file onto itself.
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
                Console.WriteLine("Signed APK staged successfully!");
                Console.ResetColor();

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
